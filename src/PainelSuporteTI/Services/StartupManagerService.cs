using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Win32;
using PainelSuporteTI.Models;

namespace PainelSuporteTI.Services;

/// <summary>
/// [PT-BR] Servico responsavel pelo gerenciamento de aplicativos de inicializacao automatica do Windows.
/// [EN]    Service responsible for managing Windows automatic startup applications.
/// </summary>
public static class StartupManagerService
{
    private const string RunSubKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string RunDisabledSubKey = @"Software\Microsoft\Windows\CurrentVersion\Run-Disabled";
    private const string RunWow64SubKey = @"Software\WOW6432Node\Microsoft\Windows\CurrentVersion\Run";
    private const string RunWow64DisabledSubKey = @"Software\WOW6432Node\Microsoft\Windows\CurrentVersion\Run-Disabled";

    /// <summary>
    /// [PT-BR] Coleta assincronamente todos os itens configurados para iniciar com o Windows no Registro e nas Pastas de Inicializacao.
    /// [EN]    Asynchronously collects all startup items configured in the Windows Registry and Startup folders.
    /// </summary>
    public static async Task<List<StartupItem>> ListarItensInicializacaoAsync()
    {
        return await Task.Run(() =>
        {
            var lista = new List<StartupItem>();

            try
            {
                // [PT-BR] 1. Registro do Usuario Atual (HKCU - Habilitados e Desabilitados)
                // [EN]    1. Current User Registry (HKCU - Enabled and Disabled)
                ColetarDoRegistro(Registry.CurrentUser, RunSubKey, StartupLocationType.CurrentUserRegistry, true, lista);
                ColetarDoRegistro(Registry.CurrentUser, RunDisabledSubKey, StartupLocationType.CurrentUserRegistry, false, lista);

                // [PT-BR] 2. Registro da Maquina (HKLM - Habilitados e Desabilitados)
                // [EN]    2. Local Machine Registry (HKLM - Enabled and Disabled)
                ColetarDoRegistro(Registry.LocalMachine, RunSubKey, StartupLocationType.LocalMachineRegistry, true, lista);
                ColetarDoRegistro(Registry.LocalMachine, RunDisabledSubKey, StartupLocationType.LocalMachineRegistry, false, lista);

                // [PT-BR] 3. Registro da Maquina 32-bit em 64-bit (Wow6432Node)
                // [EN]    3. 32-bit on 64-bit Local Machine Registry (Wow6432Node)
                ColetarDoRegistro(Registry.LocalMachine, RunWow64SubKey, StartupLocationType.LocalMachineRegistry, true, lista);
                ColetarDoRegistro(Registry.LocalMachine, RunWow64DisabledSubKey, StartupLocationType.LocalMachineRegistry, false, lista);

                // [PT-BR] 4. Pasta de Inicializacao do Usuario Atual (Startup Folder)
                // [EN]    4. Current User Startup Folder
                var pastaUsuario = Environment.GetFolderPath(Environment.SpecialFolder.Startup);
                ColetarDaPasta(pastaUsuario, StartupLocationType.UserStartupFolder, lista);

                // [PT-BR] 5. Pasta de Inicializacao Global de Todos os Usuarios (Common Startup Folder)
                // [EN]    5. Common Startup Folder for All Users
                var pastaGlobal = Environment.GetFolderPath(Environment.SpecialFolder.CommonStartup);
                ColetarDaPasta(pastaGlobal, StartupLocationType.CommonStartupFolder, lista);
            }
            catch (Exception ex)
            {
                LogService.EscreverLog($"Erro ao listar programas de inicializacao / Startup list error: {ex.Message}");
            }

            return lista;
        });
    }

    /// <summary>
    /// [PT-BR] Varre uma chave de registro especifica e adiciona os itens encontrados na lista.
    /// [EN]    Scans a specific registry key and appends found items to the list.
    /// </summary>
    private static void ColetarDoRegistro(RegistryKey rootKey, string subKeyPath, StartupLocationType tipo, bool habilitado, List<StartupItem> lista)
    {
        try
        {
            using var key = rootKey.OpenSubKey(subKeyPath, false);
            if (key == null) return;

            var nomesValores = key.GetValueNames();
            foreach (var nome in nomesValores)
            {
                var comando = key.GetValue(nome)?.ToString() ?? string.Empty;
                if (string.IsNullOrWhiteSpace(comando)) continue;

                var caminhoExe = ExtrairCaminhoExecutavel(comando);
                var arquivoExiste = !string.IsNullOrEmpty(caminhoExe) && File.Exists(caminhoExe);

                var localDescricao = tipo switch
                {
                    StartupLocationType.CurrentUserRegistry => LocalizationService.IsEnglish ? "User Registry (HKCU)" : "Registro do Usuário (HKCU)",
                    StartupLocationType.LocalMachineRegistry => LocalizationService.IsEnglish ? "System Registry (HKLM)" : "Registro da Máquina (HKLM)",
                    _ => "Registry"
                };

                lista.Add(new StartupItem
                {
                    Name = nome,
                    Command = comando,
                    ExecutablePath = caminhoExe,
                    LocationType = tipo,
                    LocationDisplayName = localDescricao,
                    IsEnabled = habilitado,
                    FileExists = arquivoExiste,
                    RegistryKeyOrFilePath = subKeyPath
                });
            }
        }
        catch { }
    }

    /// <summary>
    /// [PT-BR] Varre uma pasta de inicializacao procurando atalhos (.lnk) ativos ou desativados (.disabled).
    /// [EN]    Scans a startup folder searching for active shortcuts (.lnk) or disabled ones (.disabled).
    /// </summary>
    private static void ColetarDaPasta(string pastaCaminho, StartupLocationType tipo, List<StartupItem> lista)
    {
        try
        {
            if (!Directory.Exists(pastaCaminho)) return;

            var localDescricao = tipo switch
            {
                StartupLocationType.UserStartupFolder => LocalizationService.IsEnglish ? "User Startup Folder" : "Pasta Inicializar (Usuário)",
                StartupLocationType.CommonStartupFolder => LocalizationService.IsEnglish ? "Common Startup Folder" : "Pasta Inicializar (Global)",
                _ => "Startup Folder"
            };

            var arquivos = Directory.GetFiles(pastaCaminho);
            foreach (var arquivo in arquivos)
            {
                var extensao = Path.GetExtension(arquivo).ToLowerInvariant();
                var nomeSemExt = Path.GetFileNameWithoutExtension(arquivo);

                bool habilitado = extensao == ".lnk";
                bool desabilitado = extensao == ".disabled";

                if (!habilitado && !desabilitado) continue;

                // [PT-BR] Remove o sufixo .lnk se for um arquivo desativado para exibir o nome limpo
                // [EN]    Strips .lnk suffix if disabled to display clean application name
                var nomeFinal = desabilitado && nomeSemExt.EndsWith(".lnk", StringComparison.OrdinalIgnoreCase)
                    ? Path.GetFileNameWithoutExtension(nomeSemExt)
                    : nomeSemExt;

                lista.Add(new StartupItem
                {
                    Name = nomeFinal,
                    Command = arquivo,
                    ExecutablePath = arquivo,
                    LocationType = tipo,
                    LocationDisplayName = localDescricao,
                    IsEnabled = habilitado,
                    FileExists = true,
                    RegistryKeyOrFilePath = arquivo
                });
            }
        }
        catch { }
    }

    /// <summary>
    /// [PT-BR] Alterna com seguranca o status de um item (Ativo <-> Desativado) sem perder os parametros originais.
    /// [EN]    Safely toggles item status (Enabled <-> Disabled) without losing original parameters.
    /// </summary>
    public static bool AlternarStatusItem(StartupItem item)
    {
        try
        {
            if (item.LocationType == StartupLocationType.CurrentUserRegistry ||
                item.LocationType == StartupLocationType.LocalMachineRegistry)
            {
                var root = item.LocationType == StartupLocationType.CurrentUserRegistry
                    ? Registry.CurrentUser
                    : Registry.LocalMachine;

                var chaveOrigem = item.IsEnabled ? RunSubKey : RunDisabledSubKey;
                var chaveDestino = item.IsEnabled ? RunDisabledSubKey : RunSubKey;

                // [PT-BR] 1. Abre a chave de origem para ler e remover o valor
                // [EN]    1. Opens source key to read and delete value
                using (var keyOrigem = root.OpenSubKey(chaveOrigem, true))
                {
                    if (keyOrigem == null) return false;
                    var valorComando = keyOrigem.GetValue(item.Name);
                    if (valorComando == null) return false;

                    // [PT-BR] 2. Cria ou abre a chave de destino e grava o valor
                    // [EN]    2. Creates or opens destination key and writes value
                    using (var keyDestino = root.CreateSubKey(chaveDestino, true))
                    {
                        keyDestino.SetValue(item.Name, valorComando);
                    }

                    // [PT-BR] 3. Remove da chave original com seguranca
                    // [EN]    3. Safely removes from original source key
                    keyOrigem.DeleteValue(item.Name, false);
                }

                item.IsEnabled = !item.IsEnabled;
                item.RegistryKeyOrFilePath = chaveDestino;

                LogService.EscreverLog($"Startup item {(item.IsEnabled ? "Enabled" : "Disabled")}: {item.Name} ({item.LocationDisplayName})");
                return true;
            }
            else
            {
                // [PT-BR] Tratamento para pastas de inicializacao: renomeia a extensao do atalho
                // [EN]    Startup folder handling: renames the shortcut extension
                var caminhoAtual = item.RegistryKeyOrFilePath;
                if (!File.Exists(caminhoAtual)) return false;

                string novoCaminho;
                if (item.IsEnabled)
                {
                    novoCaminho = caminhoAtual + ".disabled";
                }
                else
                {
                    novoCaminho = caminhoAtual.EndsWith(".disabled", StringComparison.OrdinalIgnoreCase)
                        ? caminhoAtual[..^9]
                        : caminhoAtual + ".lnk";
                }

                File.Move(caminhoAtual, novoCaminho, true);
                item.IsEnabled = !item.IsEnabled;
                item.RegistryKeyOrFilePath = novoCaminho;
                item.ExecutablePath = novoCaminho;

                LogService.EscreverLog($"Startup shortcut {(item.IsEnabled ? "Enabled" : "Disabled")}: {item.Name}");
                return true;
            }
        }
        catch (Exception ex)
        {
            LogService.EscreverLog($"Falha ao alternar status / Failed to toggle startup item: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// [PT-BR] Exclui permanentemente um item de inicializacao (util para remover entradas orfas de programas desinstalados).
    /// [EN]    Permanently deletes a startup item (useful for removing orphaned entries of uninstalled software).
    /// </summary>
    public static bool ExcluirItem(StartupItem item)
    {
        try
        {
            if (item.LocationType == StartupLocationType.CurrentUserRegistry ||
                item.LocationType == StartupLocationType.LocalMachineRegistry)
            {
                var root = item.LocationType == StartupLocationType.CurrentUserRegistry
                    ? Registry.CurrentUser
                    : Registry.LocalMachine;

                var chaveAlvo = item.IsEnabled ? RunSubKey : RunDisabledSubKey;
                using var key = root.OpenSubKey(chaveAlvo, true);
                if (key != null)
                {
                    key.DeleteValue(item.Name, false);
                    LogService.EscreverLog($"Startup registry item deleted: {item.Name}");
                    return true;
                }
            }
            else
            {
                if (File.Exists(item.RegistryKeyOrFilePath))
                {
                    File.Delete(item.RegistryKeyOrFilePath);
                    LogService.EscreverLog($"Startup file deleted: {item.Name}");
                    return true;
                }
            }
            return false;
        }
        catch (Exception ex)
        {
            LogService.EscreverLog($"Erro ao excluir item / Error deleting startup item: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// [PT-BR] Abre o Windows Explorer apontando e selecionando o executavel do programa no disco.
    /// [EN]    Opens Windows Explorer highlighting and selecting the program executable on disk.
    /// </summary>
    public static void AbrirLocalArquivo(StartupItem item)
    {
        try
        {
            var caminho = item.ExecutablePath;
            if (!string.IsNullOrEmpty(caminho) && File.Exists(caminho))
            {
                Process.Start("explorer.exe", $"/select,\"{caminho}\"");
            }
            else if (!string.IsNullOrEmpty(item.RegistryKeyOrFilePath) && File.Exists(item.RegistryKeyOrFilePath))
            {
                Process.Start("explorer.exe", $"/select,\"{item.RegistryKeyOrFilePath}\"");
            }
            else
            {
                // [PT-BR] Se o executavel nao existir mais, abre a pasta do Windows onde ficava a chave
                // [EN]    If binary does not exist, open default Windows folder
                Process.Start("explorer.exe", Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles));
            }
        }
        catch { }
    }

    /// <summary>
    /// [PT-BR] Extrai o caminho limpo do arquivo executavel (.exe) a partir de uma linha de comando com aspas e argumentos.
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
