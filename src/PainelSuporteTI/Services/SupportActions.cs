namespace PainelSuporteTI.Services;

/// <summary>
/// [PT-BR] Repositorio central contendo os comandos e rotinas administrativas que o C# executa no Windows.
/// [EN]    Central repository containing the administrative routines and command pipelines executed by C# on Windows.
/// </summary>
public static class SupportActions
{
    // [PT-BR] Funcoes auxiliares injetadas para deteccao do perfil do usuario real e medicao de diretorios
    // [EN]    Injected helper functions for interactive user profile detection and folder sizing
    private const string HelperFunctions = @"
function Obter-UsuarioLogado {
    $nome = (Get-CimInstance Win32_ComputerSystem).UserName
    if (-not $nome) { return $null }
    try {
        $sid = (New-Object Security.Principal.NTAccount $nome).Translate([Security.Principal.SecurityIdentifier]).Value
        $perfil = (Get-ItemProperty ""HKLM:\SOFTWARE\Microsoft\Windows NT\CurrentVersion\ProfileList\$sid"" -ErrorAction Stop).ProfileImagePath
        return [pscustomobject]@{ Nome = $nome; Sid = $sid; Perfil = $perfil }
    } catch {
        return [pscustomobject]@{ Nome = $nome; Sid = $null; Perfil = $null }
    }
}
function Tamanho-Pasta([string]$caminho) {
    if (-not (Test-Path $caminho)) { return 0 }
    (Get-ChildItem $caminho -Recurse -Force -File -ErrorAction SilentlyContinue | Measure-Object Length -Sum).Sum
}
function Limpar-Pasta([string]$caminho, [int]$diasMinimos = 1) {
    if (-not (Test-Path $caminho)) { return 0 }
    $antes = Tamanho-Pasta $caminho
    $limite = (Get-Date).AddDays(-$diasMinimos)
    Get-ChildItem $caminho -Recurse -Force -File -ErrorAction SilentlyContinue |
        Where-Object { $_.LastWriteTime -lt $limite } |
        Remove-Item -Force -ErrorAction SilentlyContinue
    Get-ChildItem $caminho -Recurse -Force -Directory -ErrorAction SilentlyContinue |
        Sort-Object { $_.FullName.Length } -Descending |
        Where-Object { -not (Get-ChildItem $_.FullName -Force -ErrorAction SilentlyContinue) } |
        Remove-Item -Force -ErrorAction SilentlyContinue
    return [math]::Max(0, $antes - (Tamanho-Pasta $caminho))
}
function MB([double]$bytes) { '{0:N0} MB' -f ($bytes / 1MB) }
function GB([double]$bytes) { '{0:N0} GB' -f ($bytes / 1GB) }
";

    /// <summary>
    /// [PT-BR] Limpeza de arquivos temporarios no Windows e no perfil do usuario ativo.
    /// [EN]    Temporary files cleanup for Windows Temp and active logged-in user Temp directory.
    /// </summary>
    public static string ScriptLimparTemporarios => HelperFunctions + @"
Write-Host 'Iniciando limpeza de arquivos temporarios / Starting temp cleanup...'
$usuario = Obter-UsuarioLogado
$pastas = @(""$env:windir\Temp"")
if ($usuario -and $usuario.Perfil) {
    $pastas += Join-Path $usuario.Perfil 'AppData\Local\Temp'
    Write-Host ""Perfil do usuario ativo / Active profile: $($usuario.Nome)""
} else {
    Write-Host 'Aviso: Perfil de usuario ativo nao encontrado; limpando pasta Temp do Windows.'
}
$total = 0
foreach ($p in $pastas) {
    Write-Host ""Varrendo / Scanning: $p ...""
    $liberado = Limpar-Pasta $p 1
    $total += $liberado
    Write-Host (""  Liberado em {0}: {1}"" -f $p, (MB $liberado))
}
Write-Host '----------------------------------------'
Write-Host ""TOTAL LIBERADO / FREED: $(MB $total)""
Write-Host '(Arquivos em uso ou com menos de 24h foram mantidos / Locked files or files <24h kept).'
";

    /// <summary>
    /// [PT-BR] Limpeza segura de caches de navegadores (Chrome, Edge, Firefox) sem deslogar contas nem apagar senhas ou favoritos.
    /// [EN]    Safe browser cache cleanup (Chrome, Edge, Firefox) without logging out accounts or deleting passwords/bookmarks.
    /// </summary>
    public static string ScriptLimparCacheNavegadores => HelperFunctions + @"
Write-Host 'Iniciando limpeza segura de cache dos navegadores / Starting browser cache cleanup...'
$usuario = Obter-UsuarioLogado
if (-not ($usuario -and $usuario.Perfil)) {
    Write-Host '[ERRO] Usuario ativo nao detectado / Active user profile not found.'
    return
}

# [PT-BR] Verifica se ha navegadores em execucao e avisa o operador
# [EN]    Checks if browsers are currently running and notifies operator
$navegadoresAbertos = Get-Process chrome, msedge, firefox -ErrorAction SilentlyContinue
if ($navegadoresAbertos) {
    Write-Host '[AVISO] Navegadores abertos detectados. Feche-os para liberar 100% dos arquivos.'
    Write-Host '[WARNING] Open browsers detected. Close them to allow full cache cleanup.'
}

$pastasCaches = @(
    # Google Chrome Cache
    (Join-Path $usuario.Perfil 'AppData\Local\Google\Chrome\User Data\Default\Cache'),
    (Join-Path $usuario.Perfil 'AppData\Local\Google\Chrome\User Data\Default\Code Cache'),
    (Join-Path $usuario.Perfil 'AppData\Local\Google\Chrome\User Data\ShaderCache'),

    # Microsoft Edge Cache
    (Join-Path $usuario.Perfil 'AppData\Local\Microsoft\Edge\User Data\Default\Cache'),
    (Join-Path $usuario.Perfil 'AppData\Local\Microsoft\Edge\User Data\Default\Code Cache'),
    (Join-Path $usuario.Perfil 'AppData\Local\Microsoft\Edge\User Data\ShaderCache')
)

# Mozilla Firefox Cache (Pastas de perfil dinamicas)
$caminhoFirefox = Join-Path $usuario.Perfil 'AppData\Local\Mozilla\Firefox\Profiles'
if (Test-Path $caminhoFirefox) {
    Get-ChildItem $caminhoFirefox -Directory -ErrorAction SilentlyContinue | ForEach-Object {
        $pastasCaches += Join-Path $_.FullName 'cache2'
    }
}

$totalLiberado = 0
foreach ($p in $pastasCaches) {
    if (Test-Path $p) {
        Write-Host ""Limpando / Cleaning: $p ...""
        $antes = Tamanho-Pasta $p
        Get-ChildItem $p -Recurse -Force -File -ErrorAction SilentlyContinue | Remove-Item -Force -ErrorAction SilentlyContinue
        $depois = Tamanho-Pasta $p
        $liberado = [math]::Max(0, $antes - $depois)
        $totalLiberado += $liberado
        Write-Host (""  Liberado: {0}"" -f (MB $liberado))
    }
}

Write-Host '----------------------------------------'
Write-Host ""TOTAL DE CACHE DE NAVEGADORES LIBERADO: $(MB $totalLiberado)""
Write-Host '[OK] Cookies, contas conectadas, senhas e favoritos foram mantidos 100% intactos!'
";

    /// <summary>
    /// [PT-BR] Limpeza do diretorio SoftwareDistribution\Download do Windows Update para destravar atualizacoes e liberar espaco.
    /// [EN]    Cleanup of Windows Update SoftwareDistribution\Download directory to resolve stuck updates and free storage.
    /// </summary>
    public static string ScriptLimparSoftwareDistribution => HelperFunctions + @"
Write-Host 'Iniciando limpeza da pasta SoftwareDistribution do Windows Update...'
$caminhoDownload = Join-Path $env:windir 'SoftwareDistribution\Download'

if (-not (Test-Path $caminhoDownload)) {
    Write-Host '[AVISO] Pasta SoftwareDistribution\Download nao encontrada.'
    return
}

$tamanhoAntes = Tamanho-Pasta $caminhoDownload
Write-Host (""Tamanho atual do cache de updates: {0}"" -f (MB $tamanhoAntes))

Write-Host 'Parando servico do Windows Update (wuauserv e BITS)...'
Stop-Service wuauserv -Force -ErrorAction SilentlyContinue
Stop-Service BITS -Force -ErrorAction SilentlyContinue
Start-Sleep -Seconds 2

Write-Host 'Esvaziando arquivos baixados de atualizacoes...'
Get-ChildItem $caminhoDownload -Recurse -Force -ErrorAction SilentlyContinue | Remove-Item -Recurse -Force -ErrorAction SilentlyContinue

Write-Host 'Reiniciando servicos de atualizacao...'
Start-Service wuauserv -ErrorAction SilentlyContinue
Start-Service BITS -ErrorAction SilentlyContinue

$tamanhoDepois = Tamanho-Pasta $caminhoDownload
$liberado = [math]::Max(0, $tamanhoAntes - $tamanhoDepois)

Write-Host '----------------------------------------'
Write-Host ""TOTAL LIBERADO EM SOFTWAREDISTRIBUTION: $(MB $liberado)""
Write-Host '[OK] Cache do Windows Update limpo com sucesso e servicos reiniciados!'
";

    /// <summary>
    /// [PT-BR] Verificacao de integridade e reparo de arquivos corrompidos do sistema (SFC).
    /// [EN]    System File Checker scan and automated file repair (SFC).
    /// </summary>
    public static string ScriptRepararSfc => @"
Write-Host 'Executando SFC (System File Checker)...'
Write-Host 'Isso pode levar de 5 a 15 minutos dependendo do computador. Aguarde...'
sfc /scannow
";

    /// <summary>
    /// [PT-BR] Reparo da imagem do Windows utilizando a ferramenta DISM online.
    /// [EN]    Windows system image servicing and restoration via DISM.
    /// </summary>
    public static string ScriptRepararDism => @"
Write-Host 'Executando DISM RestoreHealth...'
Write-Host 'Requer conexao com a internet e pode levar alguns minutos...'
DISM /Online /Cleanup-Image /RestoreHealth
";

    /// <summary>
    /// [PT-BR] Verificacao online da integridade do sistema de arquivos na particao C:.
    /// [EN]    Online read-only file system integrity scan on drive C:.
    /// </summary>
    public static string ScriptVerificarDisco => @"
Write-Host 'Executando verificacao de disco (chkdsk C: /scan em modo somente leitura)...'
chkdsk C: /scan
";

    /// <summary>
    /// [PT-BR] Consulta de confiabilidade fisica de discos (SMART, desgaste de SSD e contadores de erro).
    /// [EN]    Physical drive health query (SMART counters, SSD wear percentage and read errors).
    /// </summary>
    public static string ScriptSaudeDisco => HelperFunctions + @"
Write-Host '=== SAUDE FISICA DOS DISCOS / PHYSICAL DISK HEALTH ==='
Get-PhysicalDisk | ForEach-Object {
    $c = $_ | Get-StorageReliabilityCounter -ErrorAction SilentlyContinue
    [pscustomobject]@{
        Disco        = $_.FriendlyName
        Tipo         = $_.MediaType
        Tamanho      = '{0:N0} GB' -f ($_.Size / 1GB)
        Saude        = $_.HealthStatus
        Situacao     = $_.OperationalStatus
        Temperatura  = if ($c.Temperature) { ""$($c.Temperature) °C"" } else { '-' }
        Desgaste     = if ($null -ne $c.Wear) { ""$($c.Wear)%"" } else { '-' }
        ErrosLeitura = $c.ReadErrorsTotal
    }
} | Format-List

Write-Host '=== UNIDADES E ESPACO LIVRE / VOLUMES & FREE SPACE ==='
Get-Volume | Where-Object DriveLetter | Select-Object DriveLetter, FileSystemLabel,
    @{n = 'Livre'; e = { '{0:N1} GB' -f ($_.SizeRemaining / 1GB) } },
    @{n = 'Total'; e = { '{0:N1} GB' -f ($_.Size / 1GB) } } | Format-Table -AutoSize
";

    /// <summary>
    /// [PT-BR] Lista todos os discos fisicos instalados no computador (NVMe M.2, SSD SATA, HDD) com detalhes de tecnologia, saude e particoes.
    /// [EN]    Lists all installed physical disks (NVMe M.2, SATA SSD, HDD) with bus technology, health status, and mapped volumes.
    /// </summary>
    public static string ScriptListarDiscosFisicos => @"
Write-Host '=====================================================' -ForegroundColor Cyan
Write-Host '  DIAGNOSTICO DE DISCOS FISICOS (NVMe M.2, SSD & HDD)' -ForegroundColor Cyan
Write-Host '=====================================================' -ForegroundColor Cyan
Write-Host ''

try {
    $disks = Get-PhysicalDisk | Sort-Object DeviceId
    Write-Host ('Discos Fisicos Detectados / Physical Disks Detected: ' + $disks.Count) -ForegroundColor Green
    Write-Host ''

    foreach ($disk in $disks) {
        $icon = switch ($disk.BusType) {
            'NVMe' { '⚡ [NVMe M.2 PCIe]' }
            'SATA' { if ($disk.MediaType -eq 'SSD') { '💽 [SSD SATA]' } else { '💾 [HDD SATA]' } }
            'USB'  { '🔌 [USB Externo]' }
            default { '💽 [' + $disk.BusType + ']' }
        }

        $sizeGb = [math]::Round($disk.Size / 1GB, 1)
        $sizeTb = [math]::Round($disk.Size / 1TB, 2)
        $sizeStr = if ($sizeGb -ge 1000) { ""$sizeTb TB ($sizeGb GB)"" } else { ""$sizeGb GB"" }

        Write-Host '-----------------------------------------------------' -ForegroundColor DarkGray
        Write-Host ""Disco $icon - ID: $($disk.DeviceId)"" -ForegroundColor Yellow
        Write-Host ""  Modelo / Model        : $($disk.FriendlyName)"" -ForegroundColor White
        Write-Host ""  Tipo de Midia / Media : $($disk.MediaType)"" -ForegroundColor White
        Write-Host ""  Barramento / Bus      : $($disk.BusType)"" -ForegroundColor White
        Write-Host ""  Capacidade / Size     : $sizeStr"" -ForegroundColor White
        Write-Host ""  Saude / Health Status : $($disk.HealthStatus) (Status: $($disk.OperationalStatus))"" -ForegroundColor Green
        if ($disk.SerialNumber) {
            Write-Host ""  Serial Number         : $($disk.SerialNumber.Trim())"" -ForegroundColor Gray
        }

        try {
            $parts = Get-Disk -Number $disk.DeviceId | Get-Partition | Get-Volume | Where-Object { $_.DriveLetter }
            if ($parts) {
                $letters = ($parts | ForEach-Object { ""$($_.DriveLetter): [$($_.FileSystemLabel)]"" }) -join ', '
                Write-Host ""  Particoes / Volumes   : $letters"" -ForegroundColor Cyan
            }
        } catch { }
    }
} catch {
    Write-Host 'Consultando Win32_DiskDrive...' -ForegroundColor Yellow
    Get-CimInstance Win32_DiskDrive | ForEach-Object {
        $gb = [math]::Round($_.Size / 1GB, 1)
        Write-Host ""Disco: $($_.Model) - $gb GB ($($_.InterfaceType))"" -ForegroundColor White
    }
}

Write-Host ''
Write-Host '=====================================================' -ForegroundColor Cyan
Write-Host '  VOLUMES LOGICOS E ESPACO LIVRE (DRIVE LETTERS)' -ForegroundColor Cyan
Write-Host '=====================================================' -ForegroundColor Cyan
Get-PSDrive -PSProvider FileSystem | Select-Object Name, @{N='Livre (GB)';E={[math]::Round($_.Free/1GB, 1)}}, @{N='Usado (GB)';E={[math]::Round($_.Used/1GB, 1)}}, @{N='Total (GB)';E={[math]::Round(($_.Used+$_.Free)/1GB, 1)}} | Format-Table -AutoSize
";

    /// <summary>
    /// [PT-BR] Redefinicao completa da pilha TCP/IP, catalogo Winsock e liberacao/renovacao de IP.
    /// [EN]    Full network stack reset (TCP/IP, Winsock catalog, IP release/renew and DNS flush).
    /// </summary>
    public static string ScriptResetRede => @"
Write-Host 'Iniciando Redefinicao Completa de Rede / Starting Network Reset...'
ipconfig /release | Out-Null
ipconfig /flushdns
netsh winsock reset
netsh int ip reset | Out-Null
ipconfig /renew | Out-Null
Write-Host '[OK] Pilha de rede resetada com sucesso / Network stack successfully reset!'
Write-Host '[IMPORTANTE] E altamente recomendavel reiniciar o computador para concluir.'
";

    /// <summary>
    /// [PT-BR] Diagnostico de adaptadores de rede ativos e conexao Wi-Fi.
    /// [EN]    Diagnostic query for active network adapters and Wi-Fi signal metrics.
    /// </summary>
    public static string ScriptInfoRede => @"
Write-Host '=== ADAPTADORES ATIVOS E CONFIGURACAO IP / NETWORK CONFIGURATION ==='
Get-NetIPConfiguration | Where-Object { $_.NetAdapter.Status -eq 'Up' } | ForEach-Object {
    [pscustomobject]@{
        Placa   = $_.InterfaceAlias
        IP      = ($_.IPv4Address.IPAddress -join ', ')
        Gateway = ($_.IPv4DefaultGateway.NextHop -join ', ')
        DNS     = ($_.DNSServer | Where-Object AddressFamily -eq 2).ServerAddresses -join ', '
    }
} | Format-List

$wifi = netsh wlan show interfaces 2>$null | Select-String 'SSID|Sinal|Signal' | Select-Object -First 3
if ($wifi) {
    Write-Host '=== CONEXAO WI-FI / WI-FI METRICS ==='
    $wifi | ForEach-Object { Write-Host ""  $($_.Line.Trim())"" }
}
";

    /// <summary>
    /// [PT-BR] Suite de testes de conectividade ate gateway, internet, DNS e servicos Microsoft 365.
    /// [EN]    Connectivity test suite verifying Gateway, Internet, DNS and Microsoft 365 services.
    /// </summary>
    public static string ScriptTestarConectividade => @"
Write-Host '=== TESTES DE CONECTIVIDADE / CONNECTIVITY TESTS ==='
$gateway = (Get-NetIPConfiguration | Where-Object IPv4DefaultGateway | Select-Object -First 1).IPv4DefaultGateway.NextHop
$testes = @(
    @{ Nome = 'Roteador / Gateway Local'; Alvo = $gateway; Porta = $null },
    @{ Nome = 'Internet Publica (Google DNS)'; Alvo = '8.8.8.8'; Porta = $null },
    @{ Nome = 'Resolucao DNS (google.com)'; Alvo = 'google.com'; Porta = 443 },
    @{ Nome = 'Microsoft 365 / Outlook'; Alvo = 'outlook.office365.com'; Porta = 443 },
    @{ Nome = 'Microsoft Teams'; Alvo = 'teams.microsoft.com'; Porta = 443 }
)
foreach ($t in $testes) {
    if (-not $t.Alvo) { Write-Host ""[FALHA] $($t.Nome): Sem gateway configurado""; continue }
    if ($t.Porta) { $ok = Test-NetConnection $t.Alvo -Port $t.Porta -InformationLevel Quiet -WarningAction SilentlyContinue }
    else { $ok = Test-Connection $t.Alvo -Count 2 -Quiet }
    if ($ok) { Write-Host ""[OK] $($t.Nome) - Conectado com sucesso"" }
    else { Write-Host ""[FALHA] $($t.Nome) - Nao respondeu"" }
}
";

    /// <summary>
    /// [PT-BR] Esvaziamento do cache de resolucao de nomes DNS do Windows.
    /// [EN]    Flush local Windows DNS name resolution client cache.
    /// </summary>
    public static string ScriptLimparDNS => @"
Write-Host 'Limpando cache de DNS local (ipconfig /flushdns)...'
ipconfig /flushdns
Write-Host '[OK] Cache de resolucao DNS esvaziado.'
";

    /// <summary>
    /// [PT-BR] Limpeza de arquivos retidos na fila de impressao e reinicio seguro do servico Spooler.
    /// [EN]    Purge stuck printer spool queue files and safely restart the Spooler service.
    /// </summary>
    public static string ScriptLimparFilaImpressao => @"
Write-Host 'Limpando fila de impressao travada / Clearing stuck print spooler...'
Stop-Service Spooler -Force
Remove-Item ""$env:windir\System32\spool\PRINTERS\*"" -Force -ErrorAction SilentlyContinue
Start-Service Spooler
if ((Get-Service Spooler).Status -eq 'Running') {
    Write-Host '[OK] Fila limpa e servico de spooler reiniciado com sucesso.'
} else {
    Write-Host '[ERRO] Nao foi possivel reiniciar o servico Spooler.'
}
";

    /// <summary>
    /// [PT-BR] Listagem de todas as impressoras instaladas no computador.
    /// [EN]    List all configured local and network printers.
    /// </summary>
    public static string ScriptListarImpressoras => @"
Write-Host '=== IMPRESSORAS CONFIGURADAS / PRINTERS ==='
Get-Printer | Select-Object Name, PrinterStatus, PortName, Default | Format-Table -AutoSize
";

    /// <summary>
    /// [PT-BR] Coleta completa de especificacoes de hardware (placa-mae, memoria por pente, GPU, monitores e bateria).
    /// [EN]    Complete hardware inventory (motherboard, per-slot RAM sticks, GPU, WMI monitors and battery health).
    /// </summary>
    public static string ScriptFichaCompleta => ObterScriptFichaCompleta();

    /// <summary>
    /// [PT-BR] Retorna o script de ficha tecnica com caminho de salvamento customizado e idioma (PT/EN).
    /// [EN]    Returns the spec sheet script with custom output file path and language localization (PT/EN).
    /// </summary>
    public static string ObterScriptFichaCompleta(string? caminhoDestino = null, bool isEnglish = false)
    {
        string linhaDestino;
        if (!string.IsNullOrWhiteSpace(caminhoDestino))
        {
            var escaped = caminhoDestino.Replace("'", "''");
            linhaDestino = $"$arquivo = '{escaped}'";
        }
        else
        {
            var prefixo = isEnglish ? "Specs" : "Ficha";
            linhaDestino = $"$arquivo = Join-Path $env:ProgramData 'PainelTI' (\"{prefixo}_{{0}}_{{1:yyyy-MM-dd}}.txt\" -f $env:COMPUTERNAME, (Get-Date))";
        }

        var secComp = isEnglish ? "COMPUTER" : "COMPUTADOR";
        var lblNome = isEnglish ? "Name" : "Nome";
        var lblUser = isEnglish ? "Logged user" : "Usuario logado";
        var lblTipo = isEnglish ? "Chassis type" : "Tipo";
        var lblNotebook = isEnglish ? "Notebook / Laptop" : "Notebook";
        var lblDesktop = "Desktop";
        var lblModelo = isEnglish ? "Manufacturer / Model" : "Fabricante/Modelo";
        var lblSerial = isEnglish ? "Serial number" : "Numero de serie";
        var lblPlaca = isEnglish ? "Motherboard" : "Placa-mae";
        var lblDataInst = isEnglish ? "Installation date" : "Data de instalacao";
        var lblUptime = isEnglish ? "Uptime since" : "Ligado desde";

        var secCpu = isEnglish ? "PROCESSOR" : "PROCESSADOR";
        var lblCpuModelo = isEnglish ? "Model" : "Modelo";
        var lblCpuCores = isEnglish ? "Cores / threads" : "Nucleos / threads";
        var txtCores = isEnglish ? "cores" : "nucleos";
        var lblClockMax = isEnglish ? "Max clock" : "Clock max";
        var lblUsoAgora = isEnglish ? "Current load" : "Uso agora";

        var secRam = isEnglish ? "RAM MEMORY" : "MEMORIA RAM";
        var lblRamEmUso = isEnglish ? "Currently in use" : "Em uso agora";
        var txtDe = isEnglish ? "of" : "de";
        var lblSlots = isEnglish ? "Occupied slots" : "Slots ocupados";
        var txtPente = isEnglish ? "Stick" : "Pente";

        var secDiscos = isEnglish ? "PHYSICAL DISKS (NVMe M.2, SSD & HDD)" : "DISCOS FISICOS (NVMe M.2, SSD & HDD)";
        var lblDiscosDetectados = isEnglish ? "Detected disks" : "Discos detectados";
        var txtDiscosFisicos = isEnglish ? "physical drive(s)" : "disco(s) fisico(s)";
        var txtDisco = isEnglish ? "Disk" : "Disco";
        var txtSaude = isEnglish ? "Health" : "Saude";
        var txtUsb = isEnglish ? "[External USB]" : "[USB Externo]";
        var lblParticoes = isEnglish ? "  Partitions/Volumes" : "  Particoes/Volumes";

        var secVolumes = isEnglish ? "LOGICAL VOLUMES & FREE STORAGE (DRIVE LETTERS)" : "VOLUMES LOGICOS E ESPACO LIVRE (DRIVE LETTERS)";
        var txtUnidade = isEnglish ? "Drive" : "Unidade";
        var txtLivresDe = isEnglish ? "free of" : "livres de";
        var txtEmUso = isEnglish ? "in use" : "em uso";
        var txtSistema = isEnglish ? "File system" : "Sistema";

        var secGpu = isEnglish ? "GRAPHICS CARD (GPU)" : "PLACA DE VIDEO";
        var lblGpuModelo = isEnglish ? "Model" : "Modelo";
        var lblGpuRes = isEnglish ? "Resolution" : "Resolucao";

        var txtMsgSalvo = isEnglish ? "[OK] Spec sheet saved: $arquivo" : "[OK] Ficha salva em: $arquivo";
        var txtGenerating = isEnglish
            ? "Generating full hardware technical specifications sheet..."
            : "Coletando especificacoes completas de hardware / Generating full hardware inventory...";

        return HelperFunctions + $@"
Write-Host '{txtGenerating}'
$linhas = New-Object System.Collections.Generic.List[string]
function Sec([string]$t) {{ $linhas.Add(''); $linhas.Add(""--- $t ---"") }}
function Item([string]$rotulo, $valor) {{ $linhas.Add(('  {{0,-26}} {{1}}' -f $rotulo, $valor)) }}

$so = Get-CimInstance Win32_OperatingSystem
$pc = Get-CimInstance Win32_ComputerSystem
$bios = Get-CimInstance Win32_BIOS
$placa = Get-CimInstance Win32_BaseBoard
$chassi = (Get-CimInstance Win32_SystemEnclosure).ChassisTypes
$notebook = [bool]($chassi | Where-Object {{ $_ -in 8, 9, 10, 11, 12, 14, 18, 21, 30, 31, 32 }})
$usuario = Obter-UsuarioLogado
$versao = (Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\Windows NT\CurrentVersion' -ErrorAction SilentlyContinue).DisplayVersion

Sec '{secComp}'
Item '{lblNome}' $env:COMPUTERNAME
Item '{lblUser}' $(if ($usuario) {{ $usuario.Nome }} else {{ '-' }})
Item '{lblTipo}' $(if ($notebook) {{ '{lblNotebook}' }} else {{ '{lblDesktop}' }})
Item '{lblModelo}' ""$($pc.Manufacturer) $($pc.Model)""
Item '{lblSerial}' $bios.SerialNumber
Item '{lblPlaca}' ""$($placa.Manufacturer) $($placa.Product)""
Item 'BIOS' ""$($bios.SMBIOSBIOSVersion) ($('{{0:dd/MM/yyyy}}' -f $bios.ReleaseDate))""
Item 'Windows' ""$($so.Caption) $versao (build $($so.BuildNumber))""
$dataInstalacao = if ($so.InstallDate) {{ ('{{0:dd/MM/yyyy HH:mm}}' -f $so.InstallDate) }} else {{ try {{ $sec = (Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\Windows NT\CurrentVersion' -ErrorAction SilentlyContinue).InstallDate; if ($sec) {{ ('{{0:dd/MM/yyyy HH:mm}}' -f ([datetime]'1970-01-01 00:00:00').AddSeconds($sec).ToLocalTime()) }} else {{ '-' }} }} catch {{ '-' }} }}
Item '{lblDataInst}' $dataInstalacao
Item '{lblUptime}' ('{{0:dd/MM/yyyy HH:mm}}' -f $so.LastBootUpTime)

Sec '{secCpu}'
foreach ($cpu in Get-CimInstance Win32_Processor) {{
    Item '{lblCpuModelo}' $cpu.Name.Trim()
    Item '{lblCpuCores}' ""$($cpu.NumberOfCores) {txtCores} / $($cpu.NumberOfLogicalProcessors) threads""
    Item '{lblClockMax}' ('{{0:N2}} GHz' -f ($cpu.MaxClockSpeed / 1000))
    Item '{lblUsoAgora}' ""$($cpu.LoadPercentage)%""
}}

Sec '{secRam}'
$pentes = @(Get-CimInstance Win32_PhysicalMemory)
$slots = (Get-CimInstance Win32_PhysicalMemoryArray | Measure-Object MemoryDevices -Sum).Sum
$tipos = @{{ 20 = 'DDR'; 21 = 'DDR2'; 24 = 'DDR3'; 26 = 'DDR4'; 30 = 'LPDDR4'; 34 = 'DDR5'; 35 = 'LPDDR5' }}
$livre = $so.FreePhysicalMemory * 1KB
Item 'Total' (GB $pc.TotalPhysicalMemory)
Item '{lblRamEmUso}' ('{{0}} {txtDe} {{1}} ({{2:N0}}%)' -f (GB ($pc.TotalPhysicalMemory - $livre)), (GB $pc.TotalPhysicalMemory), (100 * ($pc.TotalPhysicalMemory - $livre) / $pc.TotalPhysicalMemory))
Item '{lblSlots}' $(if ($slots) {{ ""$($pentes.Count) {txtDe} $slots"" }} else {{ ""$($pentes.Count)"" }})
$i = 0
foreach ($p in $pentes) {{
    $i++
    $tipo = if ($tipos.ContainsKey([int]$p.SMBIOSMemoryType)) {{ $tipos[[int]$p.SMBIOSMemoryType] }} else {{ 'Outro' }}
    $velocidade = if ($p.ConfiguredClockSpeed) {{ $p.ConfiguredClockSpeed }} else {{ $p.Speed }}
    Item ""{txtPente} $i"" ('{{0}} {{1}} {{2}} MHz - {{3}} {{4}} ({{5}})' -f (GB $p.Capacity), $tipo, $velocidade, $p.Manufacturer, ""$($p.PartNumber)"".Trim(), $p.DeviceLocator)
}}

Sec '{secDiscos}'
$pDisks = @(Get-PhysicalDisk -ErrorAction SilentlyContinue | Sort-Object DeviceId)
if ($pDisks.Count -gt 0) {{
    Item '{lblDiscosDetectados}' ""$($pDisks.Count) {txtDiscosFisicos}""
    foreach ($d in $pDisks) {{
        $icon = switch ($d.BusType) {{
            'NVMe' {{ '[NVMe M.2 PCIe]' }}
            'SATA' {{ if ($d.MediaType -eq 'SSD') {{ '[SSD SATA]' }} else {{ '[HDD SATA]' }} }}
            'USB'  {{ '{txtUsb}' }}
            default {{ ""[$($d.BusType)]"" }}
        }}
        $sizeGb = [math]::Round($d.Size / 1GB, 1)
        $sizeTb = [math]::Round($d.Size / 1TB, 2)
        $sizeStr = if ($sizeGb -ge 1000) {{ ""$sizeTb TB ($sizeGb GB)"" }} else {{ ""$sizeGb GB"" }}
        $rotulo = ""{txtDisco} $($d.DeviceId) $icon""
        $serialStr = if ($d.SerialNumber) {{ "" | Serial: $($d.SerialNumber.Trim())"" }} else {{ '' }}
        $valorDisco = ""$($d.FriendlyName) | $sizeStr | {txtSaude}: $($d.HealthStatus)$serialStr""
        Item $rotulo $valorDisco

        try {{
            $parts = Get-Disk -Number $d.DeviceId -ErrorAction SilentlyContinue | Get-Partition -ErrorAction SilentlyContinue | Get-Volume -ErrorAction SilentlyContinue | Where-Object {{ $_.DriveLetter }}
            if ($parts) {{
                $vols = ($parts | ForEach-Object {{ ""$($_.DriveLetter): [$($_.FileSystemLabel)]"" }}) -join ', '
                Item '{lblParticoes}' $vols
            }}
        }} catch {{ }}
    }}
}} else {{
    foreach ($dd in Get-CimInstance Win32_DiskDrive -ErrorAction SilentlyContinue) {{
        $gb = [math]::Round($dd.Size / 1GB, 1)
        Item ""{txtDisco} $($dd.Index)"" ""$($dd.Model) - $gb GB ($($dd.InterfaceType))""
    }}
}}

Sec '{secVolumes}'
foreach ($v in Get-Volume -ErrorAction SilentlyContinue | Where-Object {{ $_.DriveLetter -and $_.DriveType -eq 'Fixed' -and $_.Size -gt 0 }} | Sort-Object DriveLetter) {{
    $livreGb = [math]::Round($v.SizeRemaining / 1GB, 1)
    $totalGb = [math]::Round($v.Size / 1GB, 1)
    $pct = [math]::Round((100 * ($v.Size - $v.SizeRemaining) / $v.Size), 0)
    $label = if ($v.FileSystemLabel) {{ "" [$($v.FileSystemLabel)]"" }} else {{ '' }}
    $rotuloVol = ""{txtUnidade} $($v.DriveLetter):$label""
    $descVol = ""$livreGb GB {txtLivresDe} $totalGb GB ($pct% {txtEmUso}) - {txtSistema}: $($v.FileSystem)""
    Item $rotuloVol $descVol
}}

Sec '{secGpu}'
foreach ($g in Get-CimInstance Win32_VideoController) {{
    $vramBytes = 0
    $regGpu = Get-ItemProperty 'HKLM:\SYSTEM\CurrentControlSet\Control\Class\{{4d36e968-e325-11ce-bfc1-08002be10318}}\000*' -ErrorAction SilentlyContinue |
        Where-Object {{ $_.DriverDesc -eq $g.Name -and $_.'HardwareInformation.qwMemorySize' }} | Select-Object -First 1

    if ($regGpu) {{
        $vramBytes = $regGpu.'HardwareInformation.qwMemorySize'
    }} elseif ($g.AdapterRAM -and $g.AdapterRAM -gt 0) {{
        $vramBytes = $g.AdapterRAM
    }}

    $vramGb = if ($vramBytes -ge 1GB) {{ [math]::Round($vramBytes / 1GB) }} else {{ 0 }}
    $modeloGpu = if ($vramGb -gt 0) {{ ""$($g.Name) - ${{vramGb}}GB"" }} else {{ $g.Name }}

    Item '{lblGpuModelo}' $modeloGpu
    Item 'Driver' ""$($g.DriverVersion) ($('{{0:dd/MM/yyyy}}' -f $g.DriverDate))""
    if ($g.CurrentHorizontalResolution) {{ Item '{lblGpuRes}' ""$($g.CurrentHorizontalResolution) x $($g.CurrentVerticalResolution)"" }}
}}

{linhaDestino}
$dir = Split-Path -Parent $arquivo
if (-not (Test-Path $dir)) {{ New-Item -ItemType Directory -Path $dir -Force | Out-Null }}
$linhas | Out-File -FilePath $arquivo -Encoding UTF8
$linhas | ForEach-Object {{ Write-Host $_ }}
Write-Host ''
Write-Host ""{txtMsgSalvo}""
";
    }

    /// <summary>
    /// [PT-BR] Top 10 processos ativos que mais consomem memoria RAM no momento.
    /// [EN]    Top 10 active processes with highest RAM consumption.
    /// </summary>
    public static string ScriptTopProcessos => @"
Write-Host '=== TOP 10 PROCESSOS POR CONSUMO DE MEMORIA / RAM CONSUMPTION ==='
Get-Process | Sort-Object WorkingSet64 -Descending | Select-Object -First 10 Name,
    @{n = 'Memoria MB'; e = { '{0:N0} MB' -f ($_.WorkingSet64 / 1MB) } },
    @{n = 'PID'; e = { $_.Id } } | Format-Table -AutoSize
";

    /// <summary>
    /// [PT-BR] Varredura na arvore Plug and Play em busca de componentes com codigo de erro de driver.
    /// [EN]    Plug and Play device tree scan looking for hardware devices with error status or missing drivers.
    /// </summary>
    public static string ScriptDispositivosComErro => @"
Write-Host 'Verificando dispositivos Plug and Play / Checking PnP Devices...'
$erros = Get-PnpDevice -PresentOnly | Where-Object { $_.Status -notin 'OK', 'Unknown' }
if ($erros) {
    Write-Host '[AVISO] Encontrados dispositivos com problema / Devices with issues:'
    $erros | Group-Object Status, Class, FriendlyName | ForEach-Object {
        [pscustomobject]@{
            Status      = $_.Group[0].Status
            Tipo        = $_.Group[0].Class
            Dispositivo = $_.Group[0].FriendlyName
            Qtde        = $_.Count
        }
    } | Format-Table -AutoSize
} else {
    Write-Host '[OK] Nenhum dispositivo com erro de driver ou status irregular.'
}
";

    /// <summary>
    /// [PT-BR] Busca e instalacao automatizada de atualizacoes de drivers via API COM do Windows Update.
    /// [EN]    Search and automated installation of driver updates via Windows Update COM API.
    /// </summary>
    public static string ScriptAtualizarDrivers => @"
Write-Host 'Consultando Windows Update por drivers / Searching Windows Update for drivers...'
$sessao = New-Object -ComObject Microsoft.Update.Session
$busca = $sessao.CreateUpdateSearcher()
try {
    $resultado = $busca.Search(""IsInstalled=0 and Type='Driver' and IsHidden=0"")
} catch {
    Write-Host ""[ERRO] Nao foi possivel consultar o Windows Update: $($_.Exception.Message)""
    return
}
if ($resultado.Updates.Count -eq 0) {
    Write-Host '[OK] Todos os drivers estao em dia pelo Windows Update / All drivers are up-to-date.'
    return
}
Write-Host ""Encontrados $($resultado.Updates.Count) driver(s) para atualizar:""
$lista = New-Object -ComObject Microsoft.Update.UpdateColl
foreach ($u in $resultado.Updates) {
    Write-Host "" - $($u.Title)""
    if (-not $u.EulaAccepted) { $u.AcceptEula() }
    [void]$lista.Add($u)
}
Write-Host 'Baixando drivers / Downloading drivers...'
$baixar = $sessao.CreateUpdateDownloader()
$baixar.Updates = $lista
[void]$baixar.Download()
Write-Host 'Instalando drivers / Installing drivers...'
$instalar = $sessao.CreateUpdateInstaller()
$instalar.Updates = $lista
$fim = $instalar.Install()
Write-Host ""[OK] Concluido com codigo: $($fim.ResultCode)""
if ($fim.RebootRequired) {
    Write-Host '[AVISO] Reinicializacao do computador necessaria para concluir a instalacao.'
}
";

    /// <summary>
    /// [PT-BR] Exportacao e backup de todos os drivers de terceiros instalados na maquina.
    /// [EN]    Export and backup of all installed third-party drivers.
    /// </summary>
    public static string ScriptBackupDrivers => ObterScriptBackupDrivers();

    /// <summary>
    /// [PT-BR] Retorna o script de backup de drivers com pasta de destino customizada e suporte a idioma (PT/EN).
    /// [EN]    Returns driver backup script with custom destination directory and language localization (PT/EN).
    /// </summary>
    public static string ObterScriptBackupDrivers(string? pastaDestino = null, bool isEnglish = false)
    {
        string linhaDestino;
        if (!string.IsNullOrWhiteSpace(pastaDestino))
        {
            var escaped = pastaDestino.Replace("'", "''");
            linhaDestino = $"$destino = '{escaped}'";
        }
        else
        {
            linhaDestino = @"$destino = Join-Path (Join-Path $env:ProgramData 'PainelTI') (""Drivers_{0}_{1:yyyy-MM-dd}"" -f $env:COMPUTERNAME, (Get-Date))";
        }

        var msgExportando = isEnglish
            ? @"Write-Host ""Exporting third-party drivers to: $destino ..."""
            : @"Write-Host ""Exportando drivers instalados para: $destino ...""";

        var msgSucesso = isEnglish
            ? @"Write-Host ""[OK] Driver backup completed successfully at: $destino"""
            : @"Write-Host ""[OK] Backup concluído com sucesso em: $destino""";

        return $@"
{linhaDestino}
if (-not (Test-Path $destino)) {{
    New-Item -ItemType Directory -Path $destino -Force | Out-Null
}}
{msgExportando}
Export-WindowsDriver -Online -Destination $destino | Out-Null
{msgSucesso}
";
    }

    /// <summary>
    /// [PT-BR] Verificacao de vinculo da maquina com Microsoft Entra ID / Azure AD e Intune.
    /// [EN]    Workstation join status query against Microsoft Entra ID / Azure AD and Intune.
    /// </summary>
    public static string ScriptStatusM365 => @"
Write-Host '=== VINCULO ENTRA ID / INTUNE (dsregcmd /status) ==='
$s = dsregcmd /status
$s | Select-String 'AzureAdJoined|DomainJoined|WorkplaceJoined|TenantName|DeviceId|AzureAdPrt ' |
    ForEach-Object { Write-Host ""  $($_.Line.Trim())"" }
Write-Host ''
Write-Host 'Legenda: AzureAdJoined : YES indica maquina conectada ao Microsoft 365 e gerenciavel pelo Intune.'
";

    /// <summary>
    /// [PT-BR] Disparo de sincronizacao forcada de politicas e pacotes do Microsoft Intune (PushLaunch).
    /// [EN]    Force immediate sync with Microsoft Intune compliance policies and apps (PushLaunch task).
    /// </summary>
    public static string ScriptSincronizarIntune => @"
Write-Host 'Solicitando sincronizacao com o Microsoft Intune / Triggering Intune sync...'
$tarefas = Get-ScheduledTask -ErrorAction SilentlyContinue | Where-Object TaskName -eq 'PushLaunch'
if ($tarefas) {
    $tarefas | Start-ScheduledTask
    Write-Host '[OK] Sincronizacao acionada com sucesso. Politicas e pacotes devem chegar em instantes.'
} else {
    Write-Host '[AVISO] Tarefa PushLaunch nao encontrada. Este computador pode nao estar matriculado no Intune.'
}
";

    /// <summary>
    /// [PT-BR] Fechamento seguro do Microsoft Teams e limpeza completa dos caches corrompidos.
    /// [EN]    Safe termination of Microsoft Teams and purge of corrupted local cache directories.
    /// </summary>
    public static string ScriptLimparCacheTeams => HelperFunctions + @"
Write-Host 'Iniciando limpeza de cache do Microsoft Teams / Clearing Teams cache...'
$usuario = Obter-UsuarioLogado
if (-not ($usuario -and $usuario.Perfil)) {
    Write-Host '[ERRO] Usuario ativo nao detectado.'
    return
}
Write-Host ""Encerrando processos do Teams para o usuario $($usuario.Nome)...""
Get-Process ms-teams, Teams -ErrorAction SilentlyContinue | Stop-Process -Force
Start-Sleep -Seconds 2

$caches = @(
    'AppData\Local\Packages\MSTeams_8wekyb3d8bbwe\LocalCache\Microsoft\MSTeams',
    'AppData\Roaming\Microsoft\Teams'
) | ForEach-Object { Join-Path $usuario.Perfil $_ }

foreach ($c in $caches) {
    if (Test-Path $c) {
        Remove-Item ""$c\*"" -Recurse -Force -ErrorAction SilentlyContinue
        Write-Host ""[OK] Cache limpo em: $c""
    }
}
Write-Host '[OK] Cache do Teams resetado. O usuario ja pode reabrir o aplicativo.'
";
}
