using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Management;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using PainelSuporteTI.Models;

namespace PainelSuporteTI.Services;

/// <summary>
/// [PT-BR] Servico responsavel por consultar, filtrar e alterar o estado de servicos do Windows (nativos e de terceiros).
/// [EN]    Service responsible for querying, filtering, and modifying Windows services (both native and third-party).
/// </summary>
public static class ServicesManagerService
{
    /// <summary>
    /// [PT-BR] Consulta todos os servicos instalados no Windows via WMI (Win32_Service) de forma assincrona.
    /// [EN]    Asynchronously queries all installed Windows services using WMI (Win32_Service).
    /// </summary>
    public static async Task<List<WindowsServiceItem>> ListarServicosAsync()
    {
        return await Task.Run(() =>
        {
            var lista = new List<WindowsServiceItem>();

            try
            {
                using var searcher = new ManagementObjectSearcher("SELECT Name, DisplayName, Description, PathName, State, StartMode FROM Win32_Service");
                using var results = searcher.Get();

                foreach (var obj in results)
                {
                    try
                    {
                        var name = obj["Name"]?.ToString() ?? string.Empty;
                        var displayName = obj["DisplayName"]?.ToString() ?? name;
                        var description = obj["Description"]?.ToString() ?? string.Empty;
                        var pathName = obj["PathName"]?.ToString() ?? string.Empty;
                        var state = obj["State"]?.ToString() ?? string.Empty;
                        var startMode = obj["StartMode"]?.ToString() ?? string.Empty;

                        bool isRunning = string.Equals(state, "Running", StringComparison.OrdinalIgnoreCase);
                        bool isAutomatic = string.Equals(startMode, "Auto", StringComparison.OrdinalIgnoreCase);
                        bool isDisabled = string.Equals(startMode, "Disabled", StringComparison.OrdinalIgnoreCase);

                        bool isMicrosoft = VerificarSeEhMicrosoft(pathName, displayName);

                        lista.Add(new WindowsServiceItem
                        {
                            Name = name,
                            DisplayName = displayName,
                            Description = description,
                            PathName = pathName,
                            Status = state,
                            IsRunning = isRunning,
                            StartMode = startMode,
                            IsAutomatic = isAutomatic,
                            IsDisabled = isDisabled,
                            IsMicrosoftService = isMicrosoft
                        });
                    }
                    catch
                    {
                        // [PT-BR] Ignora registros individuais corrompidos no WMI
                        // [EN]    Skip individual corrupted records in WMI
                    }
                }
            }
            catch (Exception ex)
            {
                LogService.EscreverLog($"Erro ao consultar servicos WMI / WMI services query error: {ex.Message}");
            }

            // [PT-BR] Ordena alfabeticamente pelo nome de exibicao
            // [EN]    Sort alphabetically by display name
            lista.Sort((a, b) => string.Compare(a.DisplayName, b.DisplayName, StringComparison.OrdinalIgnoreCase));
            return lista;
        });
    }

    /// <summary>
    /// [PT-BR] Determina se o servico pertence a Microsoft / Windows nativo ou se e um servico instalado por terceiros.
    /// [EN]    Determines whether the service belongs to Microsoft / native Windows or was installed by a third party.
    /// </summary>
    public static bool VerificarSeEhMicrosoft(string pathName, string displayName)
    {
        if (string.IsNullOrWhiteSpace(pathName))
        {
            // [PT-BR] Servicos de kernel ou drivers essenciais do Windows sem PathName definido
            // [EN]    Kernel services or core Windows drivers without defined PathName
            return true;
        }

        var pathLimpo = ExtrairCaminhoExecutavel(pathName);

        // [PT-BR] 1. Verificacao de pastas do sistema operacional Windows
        // [EN]    1. Check for core Windows operating system directories
        var pathUpper = pathLimpo.ToUpperInvariant();
        if (pathUpper.Contains(@"\WINDOWS\SYSTEM32\") ||
            pathUpper.Contains(@"\WINDOWS\SYSWOW64\") ||
            pathUpper.Contains(@"\WINDOWS\SERVICING\") ||
            pathUpper.Contains(@"\WINDOWS\SYSTEMAPPS\") ||
            pathUpper.Contains(@"\WINDOWS\WINSXS\") ||
            pathUpper.Contains(@"\WINDOWS\MICROSOFT.NET\"))
        {
            return true;
        }

        // [PT-BR] 2. Verificacao de metadados da empresa no arquivo executavel em disco (se existir)
        // [EN]    2. Check company metadata in the on-disk binary executable (if it exists)
        try
        {
            if (File.Exists(pathLimpo))
            {
                var versaoInfo = FileVersionInfo.GetVersionInfo(pathLimpo);
                var empresa = versaoInfo.CompanyName ?? string.Empty;
                if (empresa.Contains("Microsoft", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
        }
        catch
        {
            // [PT-BR] Nao conseguiu ler metadados do arquivo (permissao ou travamento)
            // [EN]    Could not read file metadata (permission or lock)
        }

        // [PT-BR] 3. Verificacao por nome de exibicao comum do Windows
        // [EN]    3. Check for common Windows display names
        if (displayName.StartsWith("Windows ", StringComparison.OrdinalIgnoreCase) ||
            displayName.Contains("Microsoft", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        return false;
    }

    /// <summary>
    /// [PT-BR] Alterna o modo de inicializacao do servico (de Automatico para Desativado, ou de Desativado/Manual para Automatico).
    /// [EN]    Toggles service startup mode (from Automatic to Disabled, or from Disabled/Manual to Automatic).
    /// </summary>
    public static async Task<bool> AlternarInicializacaoServicoAsync(WindowsServiceItem item)
    {
        return await Task.Run(() =>
        {
            try
            {
                // [PT-BR] Se for Automatico -> altera para Disabled. Caso contrario -> altera para Auto.
                // [EN]    If Automatic -> change to Disabled. Otherwise -> change to Auto.
                string novoModo = item.IsAutomatic ? "disabled" : "auto";

                var psi = new ProcessStartInfo
                {
                    FileName = "sc.exe",
                    Arguments = $"config \"{item.Name}\" start= {novoModo}",
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true
                };

                using var proc = Process.Start(psi);
                if (proc == null) return false;

                proc.WaitForExit(5000);
                bool sucesso = proc.ExitCode == 0;

                if (sucesso)
                {
                    if (item.IsAutomatic)
                    {
                        item.StartMode = "Disabled";
                        item.IsAutomatic = false;
                        item.IsDisabled = true;
                    }
                    else
                    {
                        item.StartMode = "Auto";
                        item.IsAutomatic = true;
                        item.IsDisabled = false;
                    }

                    LogService.EscreverLog($"Service startup changed: {item.Name} ({item.DisplayName}) -> {item.StartMode}");
                }
                else
                {
                    var erro = proc.StandardError.ReadToEnd();
                    LogService.EscreverLog($"Failed to change service startup {item.Name}: {erro}");
                }

                return sucesso;
            }
            catch (Exception ex)
            {
                LogService.EscreverLog($"Erro ao alterar inicializacao do servico {item.Name}: {ex.Message}");
                return false;
            }
        });
    }

    /// <summary>
    /// [PT-BR] Inicia ou para um servico do Windows conforme seu estado atual.
    /// [EN]    Starts or stops a Windows service based on its current operational state.
    /// </summary>
    public static async Task<bool> AlternarEstadoExecucaoServicoAsync(WindowsServiceItem item)
    {
        return await Task.Run(() =>
        {
            try
            {
                string comando = item.IsRunning ? "stop" : "start";

                var psi = new ProcessStartInfo
                {
                    FileName = "sc.exe",
                    Arguments = $"{comando} \"{item.Name}\"",
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true
                };

                using var proc = Process.Start(psi);
                if (proc == null) return false;

                proc.WaitForExit(8000);
                bool sucesso = proc.ExitCode == 0;

                if (sucesso)
                {
                    item.IsRunning = !item.IsRunning;
                    item.Status = item.IsRunning ? "Running" : "Stopped";
                    LogService.EscreverLog($"Service execution state changed: {item.Name} -> {item.Status}");
                }
                else
                {
                    var erro = proc.StandardError.ReadToEnd();
                    LogService.EscreverLog($"Failed to toggle service state {item.Name}: {erro}");
                }

                return sucesso;
            }
            catch (Exception ex)
            {
                LogService.EscreverLog($"Erro ao alterar estado do servico {item.Name}: {ex.Message}");
                return false;
            }
        });
    }

    /// <summary>
    /// [PT-BR] Abre o console tradicional do Gerenciador de Servicos do Windows (services.msc).
    /// [EN]    Opens the traditional Windows Services Management Console (services.msc).
    /// </summary>
    public static void AbrirServicesMsc()
    {
        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "services.msc",
                UseShellExecute = true
            });
            LogService.EscreverLog("services.msc opened");
        }
        catch (Exception ex)
        {
            LogService.EscreverLog($"Erro ao abrir services.msc: {ex.Message}");
        }
    }

    /// <summary>
    /// [PT-BR] Extrai o caminho limpo do arquivo executavel (.exe) a partir de uma linha de comando com aspas e parametros.
    /// [EN]    Extracts the clean executable file path (.exe) from a command line string containing quotes and parameters.
    /// </summary>
    private static string ExtrairCaminhoExecutavel(string comando)
    {
        if (string.IsNullOrWhiteSpace(comando)) return string.Empty;

        var cmd = comando.Trim();

        // [PT-BR] Caso 1: O caminho esta entre aspas (ex.: "C:\Program Files\App\app.exe" -arg)
        // [EN]    Case 1: Path is enclosed in double quotes (e.g., "C:\Program Files\App\app.exe" -arg)
        if (cmd.StartsWith("\""))
        {
            var segundoIndiceAspas = cmd.IndexOf('\"', 1);
            if (segundoIndiceAspas > 1)
            {
                return cmd.Substring(1, segundoIndiceAspas - 1);
            }
        }

        // [PT-BR] Caso 2: O caminho termina em .exe antes dos argumentos
        // [EN]    Case 2: Path ends with .exe before arguments
        var matchExe = Regex.Match(cmd, @"^(?<path>[A-Za-z]:\\[^ ]+\.exe)", RegexOptions.IgnoreCase);
        if (matchExe.Success)
        {
            return matchExe.Groups["path"].Value;
        }

        // [PT-BR] Caso 3: Pega a primeira parte separada por espaco
        // [EN]    Case 3: Takes the first space-delimited segment
        var partes = cmd.Split(' ', 2);
        return partes[0].Trim('\"');
    }
}
