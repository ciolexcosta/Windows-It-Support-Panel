using PainelSuporteTI.Services;

namespace PainelSuporteTI.Models;

/// <summary>
/// [PT-BR] Define os locais do sistema operacional onde programas de inicializacao automatica residem.
/// [EN]    Defines the operating system locations where automatic startup programs reside.
/// </summary>
public enum StartupLocationType
{
    /// <summary>
    /// [PT-BR] Registro do Usuario Atual: HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Run
    /// [EN]    Current User Registry: HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Run
    /// </summary>
    CurrentUserRegistry,

    /// <summary>
    /// [PT-BR] Registro da Maquina (Global): HKEY_LOCAL_MACHINE\Software\Microsoft\Windows\CurrentVersion\Run
    /// [EN]    Local Machine Registry (Global): HKEY_LOCAL_MACHINE\Software\Microsoft\Windows\CurrentVersion\Run
    /// </summary>
    LocalMachineRegistry,

    /// <summary>
    /// [PT-BR] Pasta de Inicializacao do Usuario: %APPDATA%\Microsoft\Windows\Start Menu\Programs\Startup
    /// [EN]    User Startup Folder: %APPDATA%\Microsoft\Windows\Start Menu\Programs\Startup
    /// </summary>
    UserStartupFolder,

    /// <summary>
    /// [PT-BR] Pasta de Inicializacao Global: %PROGRAMDATA%\Microsoft\Windows\Start Menu\Programs\Startup
    /// [EN]    All Users Startup Folder: %PROGRAMDATA%\Microsoft\Windows\Start Menu\Programs\Startup
    /// </summary>
    CommonStartupFolder
}

/// <summary>
/// [PT-BR] Representa um aplicativo ou script configurado para iniciar automaticamente com o Windows.
/// [EN]    Represents an application or script configured to start automatically with Windows.
/// </summary>
public class StartupItem
{
    /// <summary>
    /// [PT-BR] Nome amigavel ou identificador do aplicativo (ex.: "Spotify", "Discord", "OneDrive").
    /// [EN]    Friendly name or application identifier (e.g., "Spotify", "Discord", "OneDrive").
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// [PT-BR] Comando ou linha de comando completa registrada (incluindo argumentos, ex.: "C:\App\app.exe --autostart").
    /// [EN]    Full registered command line string (including parameters, e.g., "C:\App\app.exe --autostart").
    /// </summary>
    public string Command { get; set; } = string.Empty;

    /// <summary>
    /// [PT-BR] Caminho extraido do arquivo executavel no disco para verificacao de existencia.
    /// [EN]    Extracted executable file path on disk for file existence verification.
    /// </summary>
    public string ExecutablePath { get; set; } = string.Empty;

    /// <summary>
    /// [PT-BR] Tipo de local onde este item foi registrado (Registro do usuario, maquina ou pasta de atalhos).
    /// [EN]    Location type where this startup item was registered (User registry, Machine registry or Startup folder).
    /// </summary>
    public StartupLocationType LocationType { get; set; }

    /// <summary>
    /// [PT-BR] Descricao amigavel do local para exibicao na tabela da interface.
    /// [EN]    User-friendly location string to display on the UI table.
    /// </summary>
    public string LocationDisplayName => LocationType switch
    {
        StartupLocationType.CurrentUserRegistry => LocalizationService.IsEnglish ? "User Registry (HKCU)" : "Registro do Usuário (HKCU)",
        StartupLocationType.LocalMachineRegistry => LocalizationService.IsEnglish ? "System Registry (HKLM)" : "Registro da Máquina (HKLM)",
        StartupLocationType.UserStartupFolder => LocalizationService.IsEnglish ? "User Startup Folder" : "Pasta Inicializar (Usuário)",
        StartupLocationType.CommonStartupFolder => LocalizationService.IsEnglish ? "Common Startup Folder" : "Pasta Inicializar (Global)",
        _ => "Startup"
    };

    /// <summary>
    /// [PT-BR] Indica se o programa esta atualmente ativo para iniciar com o Windows.
    /// [EN]    Indicates whether the program is currently enabled to launch with Windows.
    /// </summary>
    public bool IsEnabled { get; set; } = true;

    /// <summary>
    /// [PT-BR] Informa se o arquivo executavel referenciado ainda existe no disco (ajuda a detectar 'restos' de programas desinstalados).
    /// [EN]    Reports whether the referenced binary still exists on disk (helps detect orphaned entries from uninstalled apps).
    /// </summary>
    public bool FileExists { get; set; } = true;

    /// <summary>
    /// [PT-BR] Chave de registro ou caminho de arquivo usado internamente para backup e reativacao.
    /// [EN]    Registry key path or file path used internally for backup and re-enabling operations.
    /// </summary>
    public string RegistryKeyOrFilePath { get; set; } = string.Empty;

    /// <summary>
    /// [PT-BR] Descricao amigavel do status de inicializacao ("● Enabled" / "● Ativo" vs "○ Disabled" / "○ Desativado").
    /// [EN]    User-friendly startup status description ("● Enabled" vs "○ Disabled").
    /// </summary>
    public string StatusDisplayName => IsEnabled
        ? (LocalizationService.IsEnglish ? "● Enabled" : "● Ativo")
        : (LocalizationService.IsEnglish ? "○ Disabled" : "○ Desativado");

    /// <summary>
    /// [PT-BR] Texto do botao de alternar status ("Disable" / "Desativar" vs "Enable" / "Ativar").
    /// [EN]    Toggle button text ("Disable" vs "Enable").
    /// </summary>
    public string BtnToggleText => IsEnabled
        ? (LocalizationService.IsEnglish ? "Disable" : "Desativar")
        : (LocalizationService.IsEnglish ? "Enable" : "Ativar");
}
