using PainelSuporteTI.Services;

namespace PainelSuporteTI.Models;

/// <summary>
/// [PT-BR] Representa um servico do Windows (nativo do sistema operacional ou de terceiros).
/// [EN]    Represents a Windows Service (either native OS component or third-party).
/// </summary>
public class WindowsServiceItem
{
    /// <summary>
    /// [PT-BR] Nome interno do servico usado pelo gerenciador de controle de servicos (SCM) (ex.: "wuauserv", "gupdate").
    /// [EN]    Internal service identifier used by the Service Control Manager (SCM) (e.g., "wuauserv", "gupdate").
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// [PT-BR] Nome amigavel de exibicao do servico (ex.: "Windows Update", "Google Update Service").
    /// [EN]    Friendly display name of the service (e.g., "Windows Update", "Google Update Service").
    /// </summary>
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>
    /// [PT-BR] Descricao detalhada do proposito do servico no sistema.
    /// [EN]    Detailed description explaining the service purpose on the system.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// [PT-BR] Caminho completo do executavel (.exe) e parametros que executam o servico.
    /// [EN]    Full executable binary path (.exe) and arguments executing the service.
    /// </summary>
    public string PathName { get; set; } = string.Empty;

    /// <summary>
    /// [PT-BR] Estado operacional atual retornado pelo Windows (ex.: "Running", "Stopped", "Paused").
    /// [EN]    Current operational state reported by Windows (e.g., "Running", "Stopped", "Paused").
    /// </summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>
    /// [PT-BR] Indica se o servico esta atualmente em execucao ativa na memoria.
    /// [EN]    Indicates whether the service is currently actively running in memory.
    /// </summary>
    public bool IsRunning { get; set; }

    /// <summary>
    /// [PT-BR] Modo de inicializacao original do servico ("Auto", "Manual", "Disabled").
    /// [EN]    Original startup mode configuration ("Auto", "Manual", "Disabled").
    /// </summary>
    public string StartMode { get; set; } = string.Empty;

    /// <summary>
    /// [PT-BR] Indica se o servico esta configurado para iniciar automaticamente junto com a inicializacao do SO.
    /// [EN]    Indicates whether the service is configured to start automatically with OS boot.
    /// </summary>
    public bool IsAutomatic { get; set; }

    /// <summary>
    /// [PT-BR] Indica se a inicializacao do servico esta completamente desativada.
    /// [EN]    Indicates whether service startup is currently disabled.
    /// </summary>
    public bool IsDisabled { get; set; }

    /// <summary>
    /// [PT-BR] Identifica se e um servico essencial nativo da Microsoft / Windows (baseado no caminho do executavel).
    /// [EN]    Identifies if this is a native Microsoft / Windows OS service (based on executable path analysis).
    /// </summary>
    public bool IsMicrosoftService { get; set; }

    /// <summary>
    /// [PT-BR] Descricao amigavel da categoria para badges visuais ("Windows / Microsoft" vs "Terceiros / Não-Windows").
    /// [EN]    Friendly category string for UI badges ("Windows / Microsoft" vs "Third-Party / Non-Windows").
    /// </summary>
    public string CategoryDisplayName => IsMicrosoftService
        ? (LocalizationService.IsEnglish ? "Windows / Microsoft" : "Windows / Microsoft")
        : (LocalizationService.IsEnglish ? "Third-Party / Non-Windows" : "Terceiros / Não-Windows");

    /// <summary>
    /// [PT-BR] Descricao amigavel do modo de inicializacao para a interface.
    /// [EN]    User-friendly startup mode description for the UI.
    /// </summary>
    public string StartModeDisplayName => StartMode switch
    {
        "Auto" => LocalizationService.IsEnglish ? "Automatic (With OS)" : "Automático (Com o SO)",
        "Manual" => LocalizationService.IsEnglish ? "Manual" : "Manual",
        "Disabled" => LocalizationService.IsEnglish ? "Disabled" : "Desativado",
        _ => StartMode
    };

    /// <summary>
    /// [PT-BR] Descricao amigavel do estado de execucao ("● Running" / "● Em Execução" vs "○ Stopped" / "○ Parado").
    /// [EN]    Friendly execution state description ("● Running" vs "○ Stopped").
    /// </summary>
    public string StatusDisplayName => IsRunning
        ? (LocalizationService.IsEnglish ? "● Running" : "● Em Execução")
        : (LocalizationService.IsEnglish ? "○ Stopped" : "○ Parado");

    /// <summary>
    /// [PT-BR] Texto amigavel do botao de iniciar ou interromper servico.
    /// [EN]    User-friendly button text to start or stop service.
    /// </summary>
    public string BtnStateText => IsRunning
        ? (LocalizationService.IsEnglish ? "⏹️ Stop" : "⏹️ Parar")
        : (LocalizationService.IsEnglish ? "▶️ Start" : "▶️ Iniciar");

    /// <summary>
    /// [PT-BR] Texto amigavel do botao de desativar ou ativar inicializacao automatica.
    /// [EN]    User-friendly button text to disable or enable automatic startup.
    /// </summary>
    public string BtnStartupText => IsAutomatic
        ? (LocalizationService.IsEnglish ? "Disable" : "Desativar")
        : (LocalizationService.IsEnglish ? "Enable (Auto)" : "Ativar (Auto)");
}
