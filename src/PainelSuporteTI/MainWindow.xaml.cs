using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using PainelSuporteTI.Services;

namespace PainelSuporteTI;

/// <summary>
/// [PT-BR] Janela principal do Painel de Suporte TI gerenciando navegacao, telemetria e o terminal de saida.
/// [EN]    Main window of the IT Support Panel managing navigation, telemetry and output terminal.
/// </summary>
public partial class MainWindow : Window
{
    private CancellationTokenSource? _cts;
    private bool _isExecuting = false;
    private string _currentActionName = "";
    private System.Collections.Generic.List<PainelSuporteTI.Models.WindowsServiceItem> _todosServicos = new();
    private PainelSuporteTI.Models.DashboardInfo? _lastDashboardInfo;

    public MainWindow()
    {
        InitializeComponent();
        Loaded += MainWindow_Loaded;
    }

    /// <summary>
    /// [PT-BR] Evento disparado quando a janela e carregada pela primeira vez.
    /// [EN]    Event triggered when the window is loaded for the first time.
    /// </summary>
    private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        AplicarIdioma();
        VerificarAdmin();
        await CarregarDashboardAsync();
        CarregarLogs();
        
        var msgInicial = LocalizationService.IsEnglish 
            ? "=== Windows IT Support Panel successfully started ===\nSelect an option from the menu or use the Dashboard quick actions."
            : "=== Painel de Suporte TI iniciado com sucesso ===\nSelecione uma opção no menu ou utilize os atalhos rápidos do Dashboard.";
        AdicionarLinhaTerminal(msgInicial, false);
    }

    /// <summary>
    /// [PT-BR] Verifica se a janela esta elevada como Administrador e atualiza o badge visual.
    /// [EN]    Verifies whether the window is elevated as Administrator and updates visual badge.
    /// </summary>
    private void VerificarAdmin()
    {
        var isAdmin = PowerShellRunner.EhAdmin();
        if (isAdmin)
        {
            TxtAdminBadge.Text = LocalizationService.Get("AdminMode");
            TxtAdminBadge.Foreground = (Brush)FindResource("Success");
        }
        else
        {
            TxtAdminBadge.Text = LocalizationService.Get("UserMode");
            TxtAdminBadge.Foreground = (Brush)FindResource("Warning");
            var aviso = LocalizationService.IsEnglish
                ? "[WARNING] Panel was not started as Administrator. Some system functions may fail."
                : "[AVISO] O painel não foi aberto como Administrador. Algumas funções do sistema podem falhar.";
            AdicionarLinhaTerminal(aviso, true);
        }
    }

    /// <summary>
    /// [PT-BR] Alterna dinamicamente o idioma da aplicacao entre Portugues e Ingles.
    /// [EN]    Dynamically toggles application language between Portuguese and English.
    /// </summary>
    private void BtnIdioma_Click(object sender, RoutedEventArgs e)
    {
        LocalizationService.CurrentLanguage = LocalizationService.IsEnglish ? AppLanguage.PT : AppLanguage.EN;
        AplicarIdioma();
        VerificarAdmin();
    }

    /// <summary>
    /// [PT-BR] Atualiza todos os textos e rotulos de todos os controles para o idioma selecionado.
    /// [EN]    Updates all UI text and control labels to the selected language.
    /// </summary>
    private void AplicarIdioma()
    {
        Title = LocalizationService.Get("WindowTitle");
        TxtAppTitle.Text = LocalizationService.Get("AppTitle");
        TxtAppSubtitle.Text = LocalizationService.Get("AppSubtitle");
        TxtSecGeral.Text = LocalizationService.Get("SecGeral");
        TxtSecRotinas.Text = LocalizationService.Get("SecRotinas");
        TxtSecAuditoria.Text = LocalizationService.Get("SecAuditoria");
        TxtSecInfo.Text = LocalizationService.Get("SecInfo");
        BtnAtualizarGeral.Content = LocalizationService.Get("BtnRefresh");
        BtnIdioma.Content = LocalizationService.Get("BtnLang");

        // Menu Lateral / Sidebar
        TxtNavDashboard.Text = LocalizationService.Get("NavDashboard");
        TxtNavManutencao.Text = LocalizationService.Get("NavManutencao");
        TxtNavRede.Text = LocalizationService.Get("NavRede");
        TxtNavImpressao.Text = LocalizationService.Get("NavImpressao");
        TxtNavDiagnostico.Text = LocalizationService.Get("NavDiagnostico");
        TxtNavDrivers.Text = LocalizationService.Get("NavDrivers");
        TxtNavM365.Text = LocalizationService.Get("NavM365");
        TxtNavStartup.Text = LocalizationService.Get("NavStartup");
        TxtNavServicos.Text = LocalizationService.Get("NavServicos");
        TxtNavLogs.Text = LocalizationService.Get("NavLogs");
        TxtNavSobre.Text = LocalizationService.Get("NavSobre");

        // Dashboard
        LblCardDevice.Text = LocalizationService.Get("CardDevice");
        LblCardCpu.Text = LocalizationService.Get("CardCpu");
        LblCardRam.Text = LocalizationService.Get("CardRam");
        LblCardDiskC.Text = LocalizationService.Get("CardDiskC");
        LblStatusActive.Text = LocalizationService.Get("StatusActive");
        LblQuickActionsTitle.Text = LocalizationService.Get("QuickActionsTitle");

        TxtQuickCleanTempTitle.Text = LocalizationService.Get("QuickCleanTempTitle");
        TxtQuickCleanTempDesc.Text = LocalizationService.Get("QuickCleanTempDesc");
        BtnQuickCleanTemp.Content = LocalizationService.Get("QuickCleanTempBtn");

        TxtQuickResetNetTitle.Text = LocalizationService.Get("QuickResetNetTitle");
        TxtQuickResetNetDesc.Text = LocalizationService.Get("QuickResetNetDesc");
        BtnQuickResetNet.Content = LocalizationService.Get("QuickResetNetBtn");

        TxtQuickSpoolerTitle.Text = LocalizationService.Get("QuickSpoolerTitle");
        TxtQuickSpoolerDesc.Text = LocalizationService.Get("QuickSpoolerDesc");
        BtnQuickSpooler.Content = LocalizationService.Get("QuickSpoolerBtn");

        TxtQuickTeamsTitle.Text = LocalizationService.Get("QuickTeamsTitle");
        TxtQuickTeamsDesc.Text = LocalizationService.Get("QuickTeamsDesc");
        BtnQuickTeams.Content = LocalizationService.Get("QuickTeamsBtn");

        // Manutencao / Maintenance
        TxtManutTempTitle.Text = LocalizationService.Get("ManutTempTitle");
        TxtManutTempDesc.Text = LocalizationService.Get("ManutTempDesc");
        BtnManutTemp.Content = LocalizationService.Get("ManutTempBtn");

        TxtManutCleanmgrTitle.Text = LocalizationService.Get("ManutCleanmgrTitle");
        TxtManutCleanmgrDesc.Text = LocalizationService.Get("ManutCleanmgrDesc");
        BtnManutCleanmgr.Content = LocalizationService.Get("ManutCleanmgrBtn");

        TxtManutSfcTitle.Text = LocalizationService.Get("ManutSfcTitle");
        TxtManutSfcDesc.Text = LocalizationService.Get("ManutSfcDesc");
        BtnManutSfc.Content = LocalizationService.Get("ManutSfcBtn");

        TxtManutDismTitle.Text = LocalizationService.Get("ManutDismTitle");
        TxtManutDismDesc.Text = LocalizationService.Get("ManutDismDesc");
        BtnManutDism.Content = LocalizationService.Get("ManutDismBtn");

        TxtManutChkdskTitle.Text = LocalizationService.Get("ManutChkdskTitle");
        TxtManutChkdskDesc.Text = LocalizationService.Get("ManutChkdskDesc");
        BtnManutChkdsk.Content = LocalizationService.Get("ManutChkdskBtn");

        TxtManutSmartTitle.Text = LocalizationService.Get("ManutSmartTitle");
        TxtManutSmartDesc.Text = LocalizationService.Get("ManutSmartDesc");
        BtnManutSmart.Content = LocalizationService.Get("ManutSmartBtn");

        TxtManutBrowserCacheTitle.Text = LocalizationService.Get("ManutBrowserCacheTitle");
        TxtManutBrowserCacheDesc.Text = LocalizationService.Get("ManutBrowserCacheDesc");
        BtnManutBrowserCache.Content = LocalizationService.Get("ManutBrowserCacheBtn");

        TxtManutSoftDistTitle.Text = LocalizationService.Get("ManutSoftDistTitle");
        TxtManutSoftDistDesc.Text = LocalizationService.Get("ManutSoftDistDesc");
        BtnManutSoftDist.Content = LocalizationService.Get("ManutSoftDistBtn");

        // Rede / Network
        TxtRedeResetTitle.Text = LocalizationService.Get("RedeResetTitle");
        TxtRedeResetDesc.Text = LocalizationService.Get("RedeResetDesc");
        BtnRedeReset.Content = LocalizationService.Get("RedeResetBtn");

        TxtRedeInfoTitle.Text = LocalizationService.Get("RedeInfoTitle");
        TxtRedeInfoDesc.Text = LocalizationService.Get("RedeInfoDesc");
        BtnRedeInfo.Content = LocalizationService.Get("RedeInfoBtn");

        TxtRedeTestTitle.Text = LocalizationService.Get("RedeTestTitle");
        TxtRedeTestDesc.Text = LocalizationService.Get("RedeTestDesc");
        BtnRedeTest.Content = LocalizationService.Get("RedeTestBtn");

        TxtRedeDnsTitle.Text = LocalizationService.Get("RedeDnsTitle");
        TxtRedeDnsDesc.Text = LocalizationService.Get("RedeDnsDesc");
        BtnRedeDns.Content = LocalizationService.Get("RedeDnsBtn");

        TxtRedeNcpaTitle.Text = LocalizationService.Get("RedeNcpaTitle");
        TxtRedeNcpaDesc.Text = LocalizationService.Get("RedeNcpaDesc");
        BtnRedeNcpa.Content = LocalizationService.Get("RedeNcpaBtn");

        // Impressao / Printing
        TxtImpSpoolerTitle.Text = LocalizationService.Get("ImpSpoolerTitle");
        TxtImpSpoolerDesc.Text = LocalizationService.Get("ImpSpoolerDesc");
        BtnImpSpooler.Content = LocalizationService.Get("ImpSpoolerBtn");

        TxtImpListTitle.Text = LocalizationService.Get("ImpListTitle");
        TxtImpListDesc.Text = LocalizationService.Get("ImpListDesc");
        BtnImpList.Content = LocalizationService.Get("ImpListBtn");

        TxtImpSettingsTitle.Text = LocalizationService.Get("ImpSettingsTitle");
        TxtImpSettingsDesc.Text = LocalizationService.Get("ImpSettingsDesc");
        BtnImpSettings.Content = LocalizationService.Get("ImpSettingsBtn");

        // Diagnostico / Diagnostics
        TxtDiagFichaTitle.Text = LocalizationService.Get("DiagFichaTitle");
        TxtDiagFichaDesc.Text = LocalizationService.Get("DiagFichaDesc");
        BtnDiagFicha.Content = LocalizationService.Get("DiagFichaBtn");

        TxtDiagTopRamTitle.Text = LocalizationService.Get("DiagTopRamTitle");
        TxtDiagTopRamDesc.Text = LocalizationService.Get("DiagTopRamDesc");
        BtnDiagTopRam.Content = LocalizationService.Get("DiagTopRamBtn");

        TxtDiagResmonTitle.Text = LocalizationService.Get("DiagResmonTitle");
        TxtDiagResmonDesc.Text = LocalizationService.Get("DiagResmonDesc");
        BtnDiagResmon.Content = LocalizationService.Get("DiagResmonBtn");

        TxtDiagDisksTitle.Text = LocalizationService.Get("DiagDisksTitle");
        TxtDiagDisksDesc.Text = LocalizationService.Get("DiagDisksDesc");
        BtnDiagDisks.Content = LocalizationService.Get("DiagDisksBtn");

        // Drivers & Updates
        TxtDrvErrorsTitle.Text = LocalizationService.Get("DrvErrorsTitle");
        TxtDrvErrorsDesc.Text = LocalizationService.Get("DrvErrorsDesc");
        BtnDrvErrors.Content = LocalizationService.Get("DrvErrorsBtn");

        TxtDrvUpdateTitle.Text = LocalizationService.Get("DrvUpdateTitle");
        TxtDrvUpdateDesc.Text = LocalizationService.Get("DrvUpdateDesc");
        BtnDrvUpdate.Content = LocalizationService.Get("DrvUpdateBtn");

        TxtDrvBackupTitle.Text = LocalizationService.Get("DrvBackupTitle");
        TxtDrvBackupDesc.Text = LocalizationService.Get("DrvBackupDesc");
        BtnDrvBackup.Content = LocalizationService.Get("DrvBackupBtn");

        TxtDrvWinUpdateTitle.Text = LocalizationService.Get("DrvWinUpdateTitle");
        TxtDrvWinUpdateDesc.Text = LocalizationService.Get("DrvWinUpdateDesc");
        BtnDrvWinUpdate.Content = LocalizationService.Get("DrvWinUpdateBtn");

        TxtDrvDevmgmtTitle.Text = LocalizationService.Get("DrvDevmgmtTitle");
        TxtDrvDevmgmtDesc.Text = LocalizationService.Get("DrvDevmgmtDesc");
        BtnDrvDevmgmt.Content = LocalizationService.Get("DrvDevmgmtBtn");

        // Microsoft 365
        TxtM365StatusTitle.Text = LocalizationService.Get("M365StatusTitle");
        TxtM365StatusDesc.Text = LocalizationService.Get("M365StatusDesc");
        BtnM365Status.Content = LocalizationService.Get("M365StatusBtn");

        TxtM365IntuneTitle.Text = LocalizationService.Get("M365IntuneTitle");
        TxtM365IntuneDesc.Text = LocalizationService.Get("M365IntuneDesc");
        BtnM365Intune.Content = LocalizationService.Get("M365IntuneBtn");

        TxtM365TeamsTitle.Text = LocalizationService.Get("M365TeamsTitle");
        TxtM365TeamsDesc.Text = LocalizationService.Get("M365TeamsDesc");
        BtnM365Teams.Content = LocalizationService.Get("M365TeamsBtn");

        // Logs
        TxtLogsHistoryTitle.Text = LocalizationService.Get("LogsHistoryTitle");
        TxtLogsHistoryDesc.Text = LocalizationService.Get("LogsHistoryDesc");
        BtnLogsOpenFolder.Content = LocalizationService.Get("LogsOpenFolderBtn");
        BtnLogsReload.Content = LocalizationService.Get("LogsReloadBtn");

        // Inicializacao / Startup
        BtnStartupRefresh.Content = LocalizationService.Get("StartupRefreshBtn");

        // Servicos / Services
        TxtServicosHeaderTitle.Text = LocalizationService.Get("TitleServicos");
        TxtServicosHeaderDesc.Text = LocalizationService.Get("SubServicos");
        ChkHideMsServices.Content = LocalizationService.Get("ServicosFilterHideMs");
        CmbItemAllServices.Content = LocalizationService.Get("ServicosFilterAll");
        CmbItemAutoOnly.Content = LocalizationService.Get("ServicosFilterAuto");
        CmbItemRunningOnly.Content = LocalizationService.Get("ServicosFilterRunning");
        BtnServicosOpenMsc.Content = LocalizationService.Get("ServicosBtnOpenMsc");
        BtnServicosRefresh.Content = LocalizationService.Get("ServicosBtnRefresh");
        TxtSearchServices.ToolTip = LocalizationService.Get("ServicosSearchPlaceholder");

        // Terminal
        LblTerminalHeader.Text = LocalizationService.Get("TerminalHeader");
        BtnCopiarTerminal.Content = LocalizationService.Get("TerminalBtnCopy");
        BtnLimparTerminal.Content = LocalizationService.Get("TerminalBtnClear");
        BtnCancelarExecucao.Content = LocalizationService.Get("TerminalBtnCancel");
        ChkAutoScroll.Content = LocalizationService.Get("TerminalAutoScroll");

        if (_isExecuting)
        {
            TxtTerminalStatus.Text = $"{LocalizationService.Get("TerminalRunning")}: {_currentActionName}...";
        }
        else
        {
            TxtTerminalStatus.Text = LocalizationService.Get("TerminalReady");
        }

        if (_lastDashboardInfo != null)
        {
            var pcLabel = LocalizationService.Get("PcLabel");
            var userLabel = LocalizationService.Get("UserLabel");
            var uptimeLabel = LocalizationService.Get("UptimePrefix");
            var installedLabel = LocalizationService.Get("InstalledPrefix");

            TxtHeaderPcInfo.Text = $"{pcLabel}: {_lastDashboardInfo.ComputerName}";
            TxtHeaderUser.Text = $"{userLabel}: {_lastDashboardInfo.LoggedUser}";
            DashTxtUptime.Text = $"{uptimeLabel}: {_lastDashboardInfo.UptimeSummary}";
            DashTxtInstallDate.Text = $"{installedLabel}: {_lastDashboardInfo.WindowsInstallDateSummary}";
            DashListDrives.ItemsSource = null;
            DashListDrives.ItemsSource = _lastDashboardInfo.StorageDrives;
        }

        if (ListStartupItems != null && ListStartupItems.ItemsSource is System.Collections.IEnumerable startupList)
        {
            ListStartupItems.ItemsSource = null;
            ListStartupItems.ItemsSource = startupList;
        }

        if (_todosServicos.Count > 0)
        {
            AplicarFiltroServicos();
        }

        AtualizarTitulosViewAtual();
    }

    /// <summary>
    /// [PT-BR] Atualiza o titulo e subtitulo da tela conforme a aba atualmente selecionada.
    /// [EN]    Updates header title and subtitle based on the currently selected navigation view.
    /// </summary>
    private void AtualizarTitulosViewAtual()
    {
        if (NavDashboard.IsChecked == true)
        {
            TxtViewTitle.Text = LocalizationService.Get("TitleDashboard");
            TxtViewSubtitle.Text = LocalizationService.Get("SubDashboard");
        }
        else if (NavManutencao.IsChecked == true)
        {
            TxtViewTitle.Text = LocalizationService.Get("TitleManutencao");
            TxtViewSubtitle.Text = LocalizationService.Get("SubManutencao");
        }
        else if (NavRede.IsChecked == true)
        {
            TxtViewTitle.Text = LocalizationService.Get("TitleRede");
            TxtViewSubtitle.Text = LocalizationService.Get("SubRede");
        }
        else if (NavImpressao.IsChecked == true)
        {
            TxtViewTitle.Text = LocalizationService.Get("TitleImpressao");
            TxtViewSubtitle.Text = LocalizationService.Get("SubImpressao");
        }
        else if (NavDiagnostico.IsChecked == true)
        {
            TxtViewTitle.Text = LocalizationService.Get("TitleDiagnostico");
            TxtViewSubtitle.Text = LocalizationService.Get("SubDiagnostico");
        }
        else if (NavDrivers.IsChecked == true)
        {
            TxtViewTitle.Text = LocalizationService.Get("TitleDrivers");
            TxtViewSubtitle.Text = LocalizationService.Get("SubDrivers");
        }
        else if (NavM365.IsChecked == true)
        {
            TxtViewTitle.Text = LocalizationService.Get("TitleM365");
            TxtViewSubtitle.Text = LocalizationService.Get("SubM365");
        }
        else if (NavStartup.IsChecked == true)
        {
            TxtViewTitle.Text = LocalizationService.Get("TitleStartup");
            TxtViewSubtitle.Text = LocalizationService.Get("SubStartup");
        }
        else if (NavServicos.IsChecked == true)
        {
            TxtViewTitle.Text = LocalizationService.Get("TitleServicos");
            TxtViewSubtitle.Text = LocalizationService.Get("SubServicos");
        }
        else if (NavLogs.IsChecked == true)
        {
            TxtViewTitle.Text = LocalizationService.Get("TitleLogs");
            TxtViewSubtitle.Text = LocalizationService.Get("SubLogs");
        }
    }

    /// <summary>
    /// [PT-BR] Carrega telemetria de hardware e atualiza os cards de CPU, RAM e Disco no Dashboard.
    /// [EN]    Loads hardware telemetry and refreshes CPU, RAM and Disk cards on Dashboard.
    /// </summary>
    private async Task CarregarDashboardAsync()
    {
        try
        {
            var info = await SystemDiagnostics.ObterDashboardInfoAsync();
            _lastDashboardInfo = info;
            var pcLabel = LocalizationService.Get("PcLabel");
            var userLabel = LocalizationService.Get("UserLabel");
            var uptimeLabel = LocalizationService.Get("UptimePrefix");

            TxtHeaderPcInfo.Text = $"{pcLabel}: {info.ComputerName}";
            TxtHeaderUser.Text = $"{userLabel}: {info.LoggedUser}";

            DashTxtModelo.Text = info.ManufacturerAndModel;
            DashTxtSerial.Text = $"Serial: {info.SerialNumber}";
            DashTxtWindows.Text = info.WindowsVersion;
            var installedLabel = LocalizationService.Get("InstalledPrefix");
            DashTxtInstallDate.Text = $"{installedLabel}: {info.WindowsInstallDateSummary}";
            DashTxtUptime.Text = $"{uptimeLabel}: {info.UptimeSummary}";

            DashTxtCpu.Text = info.CpuName;

            DashTxtRam.Text = info.RamSummary;
            DashProgressRam.Value = info.RamUsedPercent;

            DashListDrives.ItemsSource = info.StorageDrives;
        }
        catch (Exception ex)
        {
            AdicionarLinhaTerminal($"[!] Error: {ex.Message}", true);
        }
    }

    /// <summary>
    /// [PT-BR] Le os registros mais recentes do arquivo de auditoria em C:\ProgramData\PainelTI\painel.log.
    /// [EN]    Reads most recent records from audit file at C:\ProgramData\PainelTI\painel.log.
    /// </summary>
    private void CarregarLogs()
    {
        try
        {
            var linhas = LogService.ObterUltimasLinhas(100);
            TxtBoxLogHistory.Text = string.Join(Environment.NewLine, linhas);
            TxtBoxLogHistory.ScrollToEnd();
        }
        catch (Exception ex)
        {
            TxtBoxLogHistory.Text = $"Log error: {ex.Message}";
        }
    }

    /// <summary>
    /// [PT-BR] Manipulador de eventos de troca de navegacao nas opcoes do menu lateral.
    /// [EN]    Event handler for sidebar navigation view switching.
    /// </summary>
    private void Nav_Checked(object sender, RoutedEventArgs e)
    {
        if (ViewDashboard == null) return;

        // Oculta todas as telas / Hide all views
        ViewDashboard.Visibility = Visibility.Collapsed;
        ViewManutencao.Visibility = Visibility.Collapsed;
        ViewRede.Visibility = Visibility.Collapsed;
        ViewImpressao.Visibility = Visibility.Collapsed;
        ViewDiagnostico.Visibility = Visibility.Collapsed;
        ViewDrivers.Visibility = Visibility.Collapsed;
        ViewM365.Visibility = Visibility.Collapsed;
        ViewStartup.Visibility = Visibility.Collapsed;
        ViewServicos.Visibility = Visibility.Collapsed;
        ViewLogs.Visibility = Visibility.Collapsed;

        if (NavDashboard.IsChecked == true)
        {
            ViewDashboard.Visibility = Visibility.Visible;
        }
        else if (NavManutencao.IsChecked == true)
        {
            ViewManutencao.Visibility = Visibility.Visible;
        }
        else if (NavRede.IsChecked == true)
        {
            ViewRede.Visibility = Visibility.Visible;
        }
        else if (NavImpressao.IsChecked == true)
        {
            ViewImpressao.Visibility = Visibility.Visible;
        }
        else if (NavDiagnostico.IsChecked == true)
        {
            ViewDiagnostico.Visibility = Visibility.Visible;
        }
        else if (NavDrivers.IsChecked == true)
        {
            ViewDrivers.Visibility = Visibility.Visible;
        }
        else if (NavM365.IsChecked == true)
        {
            ViewM365.Visibility = Visibility.Visible;
        }
        else if (NavStartup.IsChecked == true)
        {
            ViewStartup.Visibility = Visibility.Visible;
            _ = CarregarItensInicializacaoAsync();
        }
        else if (NavServicos.IsChecked == true)
        {
            ViewServicos.Visibility = Visibility.Visible;
            _ = CarregarServicosAsync();
        }
        else if (NavLogs.IsChecked == true)
        {
            ViewLogs.Visibility = Visibility.Visible;
            CarregarLogs();
        }

        AtualizarTitulosViewAtual();
    }

    /// <summary>
    /// [PT-BR] Abre a janela de dialogo moderna Sobre com informacoes de autor, versao e licenca.
    /// [EN]    Opens modern About dialog window with author, version, and license details.
    /// </summary>
    private void BtnSobre_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var about = new AboutWindow
            {
                Owner = this
            };
            about.ShowDialog();
        }
        catch (Exception ex)
        {
            AdicionarLinhaTerminal($"[!] Erro ao abrir Sobre: {ex.Message}", true);
            MessageBox.Show($"Erro ao abrir Sobre: {ex.Message}", "Erro", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// [PT-BR] Executa uma rotina assincrona capturando a saida e atualizando o terminal em tempo real.
    /// [EN]    Executes a routine asynchronously, capturing output and streaming to the terminal in real time.
    /// </summary>
    private async Task ExecutarScriptAsync(string nomeAcao, string scriptPowerShell)
    {
        if (_isExecuting)
        {
            var aviso = LocalizationService.IsEnglish
                ? "A routine is already executing. Please wait or click 'Cancel'."
                : "Já existe uma rotina em execução no momento. Aguarde ou clique em 'Interromper'.";
            MessageBox.Show(aviso, "Busy", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        _isExecuting = true;
        _currentActionName = nomeAcao;
        _cts = new CancellationTokenSource();
        BtnCancelarExecucao.IsEnabled = true;
        TxtTerminalStatus.Text = $"{LocalizationService.Get("TerminalRunning")}: {nomeAcao}...";
        TxtTerminalStatus.Foreground = (Brush)FindResource("Accent");

        try
        {
            await PowerShellRunner.RunScriptAsync(
                scriptPowerShell,
                nomeAcao,
                (linha, isError) =>
                {
                    Dispatcher.InvokeAsync(() => AdicionarLinhaTerminal(linha, isError));
                },
                _cts.Token
            );
        }
        catch (Exception ex)
        {
            AdicionarLinhaTerminal($"[X] Exceção geral: {ex.Message}", true);
        }
        finally
        {
            _isExecuting = false;
            _currentActionName = "";
            BtnCancelarExecucao.IsEnabled = false;
            TxtTerminalStatus.Text = LocalizationService.Get("TerminalReady");
            TxtTerminalStatus.Foreground = (Brush)FindResource("Success");
            _cts?.Dispose();
            _cts = null;
        }
    }

    /// <summary>
    /// [PT-BR] Adiciona uma linha de texto na caixa do terminal visual.
    /// [EN]    Appends a line of text into the visual UI terminal text box.
    /// </summary>
    private void AdicionarLinhaTerminal(string texto, bool isError)
    {
        if (isError)
        {
            TxtTerminal.AppendText($"[!] {texto}{Environment.NewLine}");
        }
        else
        {
            TxtTerminal.AppendText($"{texto}{Environment.NewLine}");
        }

        if (ChkAutoScroll.IsChecked == true)
        {
            TxtTerminal.ScrollToEnd();
        }
    }

    // =========================================================================
    // [PT-BR] CONTROLES DO TERMINAL
    // [EN]    TERMINAL CONTROLS
    // =========================================================================

    private void BtnLimparTerminal_Click(object sender, RoutedEventArgs e)
    {
        TxtTerminal.Clear();
    }

    private void BtnCopiarTerminal_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            Clipboard.SetText(TxtTerminal.Text);
            var copiado = LocalizationService.IsEnglish
                ? "Terminal output copied to clipboard!"
                : "Conteúdo do terminal copiado para a área de transferência!";
            MessageBox.Show(copiado, "OK", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch { }
    }

    private void BtnCancelarExecucao_Click(object sender, RoutedEventArgs e)
    {
        if (_cts != null && !_cts.IsCancellationRequested)
        {
            var cancelando = LocalizationService.IsEnglish
                ? "[!] Requesting cancellation of the active process..."
                : "[!] Solicitando cancelamento do processo em andamento...";
            AdicionarLinhaTerminal(cancelando, true);
            _cts.Cancel();
        }
    }

    private async void BtnAtualizarDashboard_Click(object sender, RoutedEventArgs e)
    {
        await CarregarDashboardAsync();
        CarregarLogs();
    }

    // =========================================================================
    // [PT-BR] ROTINAS: MANUTENCAO E DISCO
    // [EN]    ROUTINES: MAINTENANCE & DISK
    // =========================================================================

    private async void BtnLimparTemp_Click(object sender, RoutedEventArgs e)
    {
        var nomeAcao = LocalizationService.IsEnglish ? "Clean Temp Files" : "Limpeza de Temporários";
        await ExecutarScriptAsync(nomeAcao, SupportActions.ScriptLimparTemporarios);
        await CarregarDashboardAsync();
    }

    private void BtnCleanmgr_Click(object sender, RoutedEventArgs e)
    {
        PowerShellRunner.IniciarProcessoExterno("cleanmgr.exe", "/d C:");
        var msg = LocalizationService.IsEnglish
            ? "[OK] Disk Cleanup tool (cleanmgr.exe) opened for drive C:."
            : "[OK] Ferramenta Limpeza de Disco (cleanmgr.exe) aberta na unidade C:.";
        AdicionarLinhaTerminal(msg, false);
    }

    private async void BtnSfc_Click(object sender, RoutedEventArgs e)
    {
        var pergunta = LocalizationService.IsEnglish
            ? "SFC scan may take between 5 and 15 minutes. Start now?"
            : "A verificação SFC pode levar entre 5 e 15 minutos. Deseja iniciar agora?";
        var titulo = LocalizationService.IsEnglish ? "Confirm SFC Repair" : "Confirmar Reparo SFC";

        if (MessageBox.Show(pergunta, titulo, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
        {
            var nomeAcao = LocalizationService.IsEnglish ? "System File Checker (SFC)" : "Verificação e Reparo de Arquivos (SFC)";
            await ExecutarScriptAsync(nomeAcao, SupportActions.ScriptRepararSfc);
        }
    }

    private async void BtnDism_Click(object sender, RoutedEventArgs e)
    {
        var pergunta = LocalizationService.IsEnglish
            ? "DISM RestoreHealth requires internet access and can take up to 20 minutes. Continue?"
            : "O DISM RestoreHealth precisa de conexão com a internet e pode levar até 20 minutos. Deseja continuar?";
        var titulo = LocalizationService.IsEnglish ? "Confirm DISM Repair" : "Confirmar Reparo DISM";

        if (MessageBox.Show(pergunta, titulo, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
        {
            var nomeAcao = LocalizationService.IsEnglish ? "Windows Image Repair (DISM)" : "Reparo da Imagem do Windows (DISM)";
            await ExecutarScriptAsync(nomeAcao, SupportActions.ScriptRepararDism);
        }
    }

    private async void BtnChkdsk_Click(object sender, RoutedEventArgs e)
    {
        var nomeAcao = LocalizationService.IsEnglish ? "Drive C: Scan (CHKDSK)" : "Verificação do Disco C: (CHKDSK)";
        await ExecutarScriptAsync(nomeAcao, SupportActions.ScriptVerificarDisco);
    }

    private async void BtnSaudeDisco_Click(object sender, RoutedEventArgs e)
    {
        var nomeAcao = LocalizationService.IsEnglish ? "Physical Disk Health (SMART)" : "Saúde Física dos Discos (SMART)";
        await ExecutarScriptAsync(nomeAcao, SupportActions.ScriptSaudeDisco);
    }

    private async void BtnLimparBrowserCache_Click(object sender, RoutedEventArgs e)
    {
        var confirmMsg = LocalizationService.IsEnglish
            ? "Clear temporary cache files for Chrome, Edge and Firefox? Logged accounts, passwords and bookmarks will remain intact."
            : "Limpar arquivos temporários de cache do Chrome, Edge e Firefox? Contas conectadas, senhas e favoritos serão mantidos intactos.";
        var confirmTitle = LocalizationService.IsEnglish ? "Browser Cache Cleanup" : "Limpeza de Navegadores";

        if (MessageBox.Show(confirmMsg, confirmTitle, MessageBoxButton.YesNo, MessageBoxImage.Information) == MessageBoxResult.Yes)
        {
            var nomeAcao = LocalizationService.IsEnglish ? "Browser Cache Cleanup" : "Limpeza de Cache de Navegadores";
            await ExecutarScriptAsync(nomeAcao, SupportActions.ScriptLimparCacheNavegadores);
            await CarregarDashboardAsync();
        }
    }

    private async void BtnLimparSoftwareDistribution_Click(object sender, RoutedEventArgs e)
    {
        var confirmMsg = LocalizationService.IsEnglish
            ? "Stop Windows Update service, purge C:\\Windows\\SoftwareDistribution\\Download and restart service? (Helps fix stuck updates)."
            : "Parar o serviço do Windows Update, esvaziar a pasta SoftwareDistribution\\Download e reiniciar o serviço? (Ajuda a destravar atualizações).";
        var confirmTitle = LocalizationService.IsEnglish ? "Windows Update Cache" : "Limpeza do Windows Update";

        if (MessageBox.Show(confirmMsg, confirmTitle, MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
        {
            var nomeAcao = LocalizationService.IsEnglish ? "Windows Update Cache Cleanup" : "Limpeza de Cache do Windows Update";
            await ExecutarScriptAsync(nomeAcao, SupportActions.ScriptLimparSoftwareDistribution);
            await CarregarDashboardAsync();
        }
    }

    // =========================================================================
    // [PT-BR] ROTINAS: REDE E CONECTIVIDADE
    // [EN]    ROUTINES: NETWORK & CONNECTIVITY
    // =========================================================================

    private async void BtnResetRede_Click(object sender, RoutedEventArgs e)
    {
        var pergunta = LocalizationService.IsEnglish
            ? "Network reset will reset Winsock, release/renew IP and flush DNS. Connection will drop temporarily and PC must be rebooted. Continue?"
            : "O reset de rede irá redefinir Winsock, liberar e renovar o IP e limpar o DNS. A conexão cairá temporariamente e será necessário reiniciar o PC. Deseja continuar?";
        var titulo = LocalizationService.IsEnglish ? "Confirm Network Reset" : "Confirmar Reset de Rede";

        if (MessageBox.Show(pergunta, titulo, MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
        {
            var nomeAcao = LocalizationService.IsEnglish ? "Full Network Reset" : "Reset Completo de Rede";
            await ExecutarScriptAsync(nomeAcao, SupportActions.ScriptResetRede);
        }
    }

    private async void BtnInfoRede_Click(object sender, RoutedEventArgs e)
    {
        var nomeAcao = LocalizationService.IsEnglish ? "Network Diagnostics" : "Informações de Rede";
        await ExecutarScriptAsync(nomeAcao, SupportActions.ScriptInfoRede);
    }

    private async void BtnTestarConexao_Click(object sender, RoutedEventArgs e)
    {
        var nomeAcao = LocalizationService.IsEnglish ? "Connectivity Tests" : "Testes de Conectividade";
        await ExecutarScriptAsync(nomeAcao, SupportActions.ScriptTestarConectividade);
    }

    private async void BtnLimparDNS_Click(object sender, RoutedEventArgs e)
    {
        var nomeAcao = LocalizationService.IsEnglish ? "Flush DNS Cache" : "Limpeza de Cache DNS";
        await ExecutarScriptAsync(nomeAcao, SupportActions.ScriptLimparDNS);
    }

    private void BtnNcpa_Click(object sender, RoutedEventArgs e)
    {
        PowerShellRunner.IniciarProcessoExterno("ncpa.cpl");
        var msg = LocalizationService.IsEnglish
            ? "[OK] Network Connections panel (ncpa.cpl) opened."
            : "[OK] Painel Conexões de Rede (ncpa.cpl) aberto.";
        AdicionarLinhaTerminal(msg, false);
    }

    // =========================================================================
    // [PT-BR] ROTINAS: IMPRESSAO E SPOOLER
    // [EN]    ROUTINES: PRINTING & SPOOLER
    // =========================================================================

    private async void BtnLimparFila_Click(object sender, RoutedEventArgs e)
    {
        var nomeAcao = LocalizationService.IsEnglish ? "Clear Print Spooler Queue" : "Limpar Fila de Impressão (Spooler)";
        await ExecutarScriptAsync(nomeAcao, SupportActions.ScriptLimparFilaImpressao);
    }

    private async void BtnListarImpressoras_Click(object sender, RoutedEventArgs e)
    {
        var nomeAcao = LocalizationService.IsEnglish ? "List Installed Printers" : "Listar Impressoras";
        await ExecutarScriptAsync(nomeAcao, SupportActions.ScriptListarImpressoras);
    }

    private void BtnAbrirImpressorasConfig_Click(object sender, RoutedEventArgs e)
    {
        PowerShellRunner.IniciarProcessoExterno("ms-settings:printers");
        var msg = LocalizationService.IsEnglish
            ? "[OK] Printers & Scanners panel opened."
            : "[OK] Painel de Impressoras e Scanners aberto.";
        AdicionarLinhaTerminal(msg, false);
    }

    // =========================================================================
    // [PT-BR] ROTINAS: DIAGNOSTICO E HARDWARE
    // [EN]    ROUTINES: DIAGNOSTICS & HARDWARE
    // =========================================================================

    private async void BtnFichaCompleta_Click(object sender, RoutedEventArgs e)
    {
        var isEn = LocalizationService.IsEnglish;
        var nomeAcao = isEn ? "Complete Hardware Specs Sheet" : "Ficha Técnica Completa de Hardware";
        var prefixo = isEn ? "Specs" : "Ficha";
        var defaultFileName = $"{prefixo}_{Environment.MachineName}_{DateTime.Now:yyyy-MM-dd}.txt";

        var sfd = new Microsoft.Win32.SaveFileDialog
        {
            Title = LocalizationService.Get("SaveDialogTitleFicha"),
            Filter = LocalizationService.Get("SaveDialogFilterTxt"),
            FileName = defaultFileName,
            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
        };

        if (sfd.ShowDialog() != true)
        {
            return;
        }

        var caminhoDestino = sfd.FileName;
        await ExecutarScriptAsync(nomeAcao, SupportActions.ObterScriptFichaCompleta(caminhoDestino, isEn));
    }

    private async void BtnTopProcessos_Click(object sender, RoutedEventArgs e)
    {
        var nomeAcao = LocalizationService.IsEnglish ? "Top RAM Consumer Processes" : "Top Processos por Consumo de RAM";
        await ExecutarScriptAsync(nomeAcao, SupportActions.ScriptTopProcessos);
    }

    private void BtnResmon_Click(object sender, RoutedEventArgs e)
    {
        PowerShellRunner.IniciarProcessoExterno("resmon.exe");
        var msg = LocalizationService.IsEnglish
            ? "[OK] Resource Monitor (resmon.exe) opened."
            : "[OK] Monitor de Recursos (resmon.exe) aberto.";
        AdicionarLinhaTerminal(msg, false);
    }

    /// <summary>
    /// [PT-BR] Executa a rotina de diagnostico completo de todos os discos fisicos do computador.
    /// [EN]    Executes the comprehensive diagnostics routine for all physical disks installed in the computer.
    /// </summary>
    private async void BtnListarDiscosFisicos_Click(object sender, RoutedEventArgs e)
    {
        var title = LocalizationService.IsEnglish ? "Physical Disks Diagnostics" : "Diagnóstico de Discos Físicos";
        await ExecutarScriptAsync(title, SupportActions.ScriptListarDiscosFisicos);
    }

    // =========================================================================
    // [PT-BR] ROTINAS: DRIVERS E WINDOWS UPDATE
    // [EN]    ROUTINES: DRIVERS & WINDOWS UPDATE
    // =========================================================================

    private async void BtnDispositivosErro_Click(object sender, RoutedEventArgs e)
    {
        var nomeAcao = LocalizationService.IsEnglish ? "Check Device Errors" : "Verificação de Dispositivos com Erro";
        await ExecutarScriptAsync(nomeAcao, SupportActions.ScriptDispositivosComErro);
    }

    private async void BtnAtualizarDrivers_Click(object sender, RoutedEventArgs e)
    {
        var pergunta = LocalizationService.IsEnglish
            ? "Check and install available driver updates via Windows Update now?"
            : "Deseja verificar e instalar atualizações de drivers pelo Windows Update agora?";
        var titulo = LocalizationService.IsEnglish ? "Update Drivers" : "Atualizar Drivers";

        if (MessageBox.Show(pergunta, titulo, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
        {
            var nomeAcao = LocalizationService.IsEnglish ? "Driver Updates (Windows Update)" : "Atualização de Drivers (Windows Update)";
            await ExecutarScriptAsync(nomeAcao, SupportActions.ScriptAtualizarDrivers);
        }
    }

    /// <summary>
    /// [PT-BR] Abre o dialogo de selecao de pasta e executa a exportacao e backup dos drivers de terceiros.
    /// [EN]    Opens folder selection dialog and executes export and backup of third-party drivers.
    /// </summary>
    private async void BtnBackupDrivers_Click(object sender, RoutedEventArgs e)
    {
        var isEn = LocalizationService.IsEnglish;
        var nomeAcao = isEn ? "Backup Third-Party Drivers" : "Backup de Drivers de Terceiros";
        var subpastaPadrao = $"Drivers_{Environment.MachineName}_{DateTime.Now:yyyy-MM-dd}";

        var ofd = new Microsoft.Win32.OpenFolderDialog
        {
            Title = LocalizationService.Get("FolderDialogTitleDrivers"),
            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
            Multiselect = false
        };

        if (ofd.ShowDialog() != true)
        {
            return;
        }

        var pastaBase = ofd.FolderName;
        if (string.IsNullOrWhiteSpace(pastaBase))
        {
            return;
        }

        // [PT-BR] Cria uma subpasta nomeada para organizar os arquivos de drivers (.inf, .sys, etc.)
        // [EN]    Creates an organized subfolder for the driver files (.inf, .sys, etc.)
        var caminhoFinal = pastaBase.EndsWith(subpastaPadrao, StringComparison.OrdinalIgnoreCase)
            ? pastaBase
            : System.IO.Path.Combine(pastaBase, subpastaPadrao);

        await ExecutarScriptAsync(nomeAcao, SupportActions.ObterScriptBackupDrivers(caminhoFinal, isEn));
    }

    private void BtnWindowsUpdate_Click(object sender, RoutedEventArgs e)
    {
        PowerShellRunner.IniciarProcessoExterno("ms-settings:windowsupdate");
        try { PowerShellRunner.IniciarProcessoExterno("UsoClient.exe", "StartScan"); } catch { }
        var msg = LocalizationService.IsEnglish
            ? "[OK] Windows Update opened and update scan triggered."
            : "[OK] Tela de Windows Update aberta e verificação iniciada.";
        AdicionarLinhaTerminal(msg, false);
    }

    private void BtnDevmgmt_Click(object sender, RoutedEventArgs e)
    {
        PowerShellRunner.IniciarProcessoExterno("devmgmt.msc");
        var msg = LocalizationService.IsEnglish
            ? "[OK] Device Manager (devmgmt.msc) opened."
            : "[OK] Gerenciador de Dispositivos (devmgmt.msc) aberto.";
        AdicionarLinhaTerminal(msg, false);
    }

    // =========================================================================
    // [PT-BR] ROTINAS: MICROSOFT 365, ENTRA ID E TEAMS
    // [EN]    ROUTINES: MICROSOFT 365, ENTRA ID & TEAMS
    // =========================================================================

    private async void BtnStatusM365_Click(object sender, RoutedEventArgs e)
    {
        var nomeAcao = LocalizationService.IsEnglish ? "Entra ID / Intune Join Status" : "Status de Vínculo Entra ID / Intune";
        await ExecutarScriptAsync(nomeAcao, SupportActions.ScriptStatusM365);
    }

    private async void BtnSincronizarIntune_Click(object sender, RoutedEventArgs e)
    {
        var nomeAcao = LocalizationService.IsEnglish ? "Force Intune Policy Sync" : "Sincronização com o Intune";
        await ExecutarScriptAsync(nomeAcao, SupportActions.ScriptSincronizarIntune);
    }

    private async void BtnLimparTeams_Click(object sender, RoutedEventArgs e)
    {
        var pergunta = LocalizationService.IsEnglish
            ? "This will terminate Microsoft Teams for the active user and clear local cache files. Continue?"
            : "Esta ação irá encerrar o Microsoft Teams da pessoa e limpar o cache local. Deseja continuar?";
        var titulo = LocalizationService.IsEnglish ? "Clear Teams Cache" : "Confirmar Limpeza de Cache Teams";

        if (MessageBox.Show(pergunta, titulo, MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
        {
            var nomeAcao = LocalizationService.IsEnglish ? "Clear Teams Cache" : "Limpeza de Cache do Teams";
            await ExecutarScriptAsync(nomeAcao, SupportActions.ScriptLimparCacheTeams);
        }
    }

    // =========================================================================
    // [PT-BR] ROTINAS: AUDITORIA E LOGS
    // [EN]    ROUTINES: AUDIT & LOGS
    // =========================================================================

    private void BtnRecarregarLogs_Click(object sender, RoutedEventArgs e)
    {
        CarregarLogs();
        var msg = LocalizationService.IsEnglish ? "[OK] Audit logs reloaded." : "[OK] Histórico de logs recarregado.";
        AdicionarLinhaTerminal(msg, false);
    }

    private void BtnAbrirPastaLogs_Click(object sender, RoutedEventArgs e)
    {
        var dir = Path.GetDirectoryName(LogService.LogFilePath);
        if (Directory.Exists(dir))
        {
            PowerShellRunner.IniciarProcessoExterno("explorer.exe", dir);
            var msg = LocalizationService.IsEnglish
                ? $"[OK] Logs folder opened: {dir}"
                : $"[OK] Pasta de logs aberta: {dir}";
            AdicionarLinhaTerminal(msg, false);
        }
        else
        {
            var msg = LocalizationService.IsEnglish
                ? $"[!] Logs folder does not exist yet: {dir}"
                : $"[!] Pasta de logs ainda não existe: {dir}";
            AdicionarLinhaTerminal(msg, true);
        }
    }

    // =========================================================================
    // [PT-BR] ROTINAS: GERENCIADOR DE INICIALIZACAO (STARTUP APPS)
    // [EN]    ROUTINES: STARTUP APPLICATIONS MANAGER
    // =========================================================================

    /// <summary>
    /// [PT-BR] Carrega a lista de programas de inicializacao automatica e vincula ao ItemsControl da interface.
    /// [EN]    Loads the automatic startup programs list and binds it to the UI ItemsControl.
    /// </summary>
    private async Task CarregarItensInicializacaoAsync()
    {
        try
        {
            var itens = await StartupManagerService.ListarItensInicializacaoAsync();
            ListStartupItems.ItemsSource = itens;

            var msg = LocalizationService.IsEnglish
                ? $"[OK] Startup applications list refreshed ({itens.Count} items found)."
                : $"[OK] Lista de inicialização carregada ({itens.Count} itens encontrados).";
            AdicionarLinhaTerminal(msg, false);
        }
        catch (Exception ex)
        {
            AdicionarLinhaTerminal($"[!] Erro ao carregar inicialização / Startup error: {ex.Message}", true);
        }
    }

    private async void BtnStartupRefresh_Click(object sender, RoutedEventArgs e)
    {
        await CarregarItensInicializacaoAsync();
    }

    private async void BtnToggleStartup_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is PainelSuporteTI.Models.StartupItem item)
        {
            var sucesso = StartupManagerService.AlternarStatusItem(item);
            if (sucesso)
            {
                var statusTxt = item.IsEnabled
                    ? (LocalizationService.IsEnglish ? "Enabled" : "Ativado")
                    : (LocalizationService.IsEnglish ? "Disabled" : "Desativado");
                
                AdicionarLinhaTerminal($"[OK] {item.Name} -> {statusTxt}", false);
                await CarregarItensInicializacaoAsync();
            }
            else
            {
                var erroTxt = LocalizationService.IsEnglish
                    ? $"[!] Could not change status of {item.Name}. Make sure the panel is running as Administrator."
                    : $"[!] Não foi possível alterar status de {item.Name}. Verifique se o painel está como Administrador.";
                AdicionarLinhaTerminal(erroTxt, true);
            }
        }
    }

    private void BtnOpenStartupLocation_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is PainelSuporteTI.Models.StartupItem item)
        {
            StartupManagerService.AbrirLocalArquivo(item);
            var msg = LocalizationService.IsEnglish
                ? $"[OK] Location opened in Windows Explorer: {item.Name}"
                : $"[OK] Local aberto no Windows Explorer: {item.Name}";
            AdicionarLinhaTerminal(msg, false);
        }
    }

    private async void BtnDeleteStartup_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is PainelSuporteTI.Models.StartupItem item)
        {
            var confirmMsg = LocalizationService.IsEnglish
                ? $"Permanently delete startup entry for '{item.Name}'?"
                : $"Excluir permanentemente a entrada de inicialização de '{item.Name}'?";
            var confirmTitle = LocalizationService.IsEnglish ? "Confirm Deletion" : "Confirmar Exclusão";

            if (MessageBox.Show(confirmMsg, confirmTitle, MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                var sucesso = StartupManagerService.ExcluirItem(item);
                if (sucesso)
                {
                    var msg = LocalizationService.IsEnglish
                        ? $"[OK] Startup entry permanently deleted: {item.Name}"
                        : $"[OK] Entrada de inicialização excluída: {item.Name}";
                    AdicionarLinhaTerminal(msg, false);
                    await CarregarItensInicializacaoAsync();
                }
                else
                {
                    var erroTxt = LocalizationService.IsEnglish
                        ? $"[!] Failed to delete startup entry for {item.Name}."
                        : $"[!] Falha ao excluir entrada de {item.Name}.";
                    AdicionarLinhaTerminal(erroTxt, true);
                }
            }
        }
    }

    // =========================================================================
    // [PT-BR] ROTINAS: GERENCIADOR DE SERVICOS DO WINDOWS E TERCEIROS
    // [EN]    ROUTINES: WINDOWS AND THIRD-PARTY SERVICES MANAGER
    // =========================================================================

    /// <summary>
    /// [PT-BR] Consulta a lista de todos os servicos do Windows via WMI e aplica os filtros ativos na interface.
    /// [EN]    Queries all Windows services list via WMI and applies active UI filters.
    /// </summary>
    private async Task CarregarServicosAsync()
    {
        try
        {
            var msgCarregando = LocalizationService.IsEnglish
                ? "Querying system services via WMI, please wait..."
                : "Consultando serviços do sistema via WMI, aguarde...";
            AdicionarLinhaTerminal(msgCarregando, false);

            _todosServicos = await ServicesManagerService.ListarServicosAsync();
            AplicarFiltroServicos();

            var msg = LocalizationService.IsEnglish
                ? $"[OK] System services loaded ({_todosServicos.Count} total services found)."
                : $"[OK] Serviços do sistema carregados ({_todosServicos.Count} serviços encontrados no total).";
            AdicionarLinhaTerminal(msg, false);
        }
        catch (Exception ex)
        {
            AdicionarLinhaTerminal($"[!] Erro ao carregar servicos / Services error: {ex.Message}", true);
        }
    }

    /// <summary>
    /// [PT-BR] Aplica os filtros selecionados pelo usuario (ocultar Microsoft, modo de inicializacao e busca por texto).
    /// [EN]    Applies user-selected filters (hide Microsoft, startup mode, and text search).
    /// </summary>
    private void AplicarFiltroServicos()
    {
        if (ListServicesItems == null || TxtServicesCount == null) return;

        bool ocultarMs = ChkHideMsServices.IsChecked == true;
        int filtroModo = CmbServiceFilter?.SelectedIndex ?? 0;
        string textoBusca = TxtSearchServices?.Text?.Trim().ToLowerInvariant() ?? string.Empty;

        var filtrados = new System.Collections.Generic.List<PainelSuporteTI.Models.WindowsServiceItem>();

        foreach (var svc in _todosServicos)
        {
            // [PT-BR] Filtro 1: Ocultar servicos nativos da Microsoft / Windows
            // [EN]    Filter 1: Hide native Microsoft / Windows services
            if (ocultarMs && svc.IsMicrosoftService)
            {
                continue;
            }

            // [PT-BR] Filtro 2: Modo de inicializacao ou estado
            // [EN]    Filter 2: Startup mode or state
            if (filtroModo == 1 && !svc.IsAutomatic) // Apenas Auto / Only Auto
            {
                continue;
            }
            if (filtroModo == 2 && !svc.IsRunning) // Apenas em Execucao / Only Running
            {
                continue;
            }

            // [PT-BR] Filtro 3: Busca por texto (Nome, DisplayName ou Path)
            // [EN]    Filter 3: Text search (Name, DisplayName or Path)
            if (!string.IsNullOrEmpty(textoBusca))
            {
                bool match = svc.DisplayName.ToLowerInvariant().Contains(textoBusca) ||
                             svc.Name.ToLowerInvariant().Contains(textoBusca) ||
                             svc.PathName.ToLowerInvariant().Contains(textoBusca);
                if (!match) continue;
            }

            filtrados.Add(svc);
        }

        ListServicesItems.ItemsSource = null;
        ListServicesItems.ItemsSource = filtrados;
        TxtServicesCount.Text = string.Format(LocalizationService.Get("ServicosCountFormat"), filtrados.Count, _todosServicos.Count);
    }

    private void FilterServices_Changed(object sender, RoutedEventArgs e)
    {
        AplicarFiltroServicos();
    }

    private void TxtSearchServices_TextChanged(object sender, TextChangedEventArgs e)
    {
        AplicarFiltroServicos();
    }

    private async void BtnServicosRefresh_Click(object sender, RoutedEventArgs e)
    {
        await CarregarServicosAsync();
    }

    private void BtnServicosOpenMsc_Click(object sender, RoutedEventArgs e)
    {
        ServicesManagerService.AbrirServicesMsc();
        var msg = LocalizationService.IsEnglish ? "[OK] services.msc opened." : "[OK] services.msc aberto.";
        AdicionarLinhaTerminal(msg, false);
    }

    private async void BtnToggleServiceState_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is PainelSuporteTI.Models.WindowsServiceItem item)
        {
            var sucesso = await ServicesManagerService.AlternarEstadoExecucaoServicoAsync(item);
            if (sucesso)
            {
                var estadoTxt = item.IsRunning
                    ? (LocalizationService.IsEnglish ? "Started" : "Iniciado")
                    : (LocalizationService.IsEnglish ? "Stopped" : "Parado");
                
                AdicionarLinhaTerminal($"[OK] {item.DisplayName} ({item.Name}) -> {estadoTxt}", false);
                AplicarFiltroServicos();
            }
            else
            {
                var erroTxt = LocalizationService.IsEnglish
                    ? $"[!] Failed to change execution state of '{item.DisplayName}'. Verify administrative privileges."
                    : $"[!] Falha ao alterar estado de '{item.DisplayName}'. Verifique se está executando como Administrador.";
                AdicionarLinhaTerminal(erroTxt, true);
            }
        }
    }

    private async void BtnToggleServiceStartup_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is PainelSuporteTI.Models.WindowsServiceItem item)
        {
            var sucesso = await ServicesManagerService.AlternarInicializacaoServicoAsync(item);
            if (sucesso)
            {
                var modoTxt = item.IsAutomatic
                    ? (LocalizationService.IsEnglish ? "Automatic (With OS)" : "Automático (Com o SO)")
                    : (LocalizationService.IsEnglish ? "Disabled" : "Desativado");
                
                AdicionarLinhaTerminal($"[OK] {item.DisplayName} ({item.Name}) startup mode -> {modoTxt}", false);
                AplicarFiltroServicos();
            }
            else
            {
                var erroTxt = LocalizationService.IsEnglish
                    ? $"[!] Failed to change startup mode of '{item.DisplayName}'. Verify administrative privileges."
                    : $"[!] Falha ao alterar inicialização de '{item.DisplayName}'. Verifique privilégios de Administrador.";
                AdicionarLinhaTerminal(erroTxt, true);
            }
        }
    }
}
