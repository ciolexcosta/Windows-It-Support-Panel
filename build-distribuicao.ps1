<#
.SYNOPSIS
    [PT-BR] Script de automação para compilar e gerar os pacotes de distribuição do Painel de Suporte TI.
    [EN]    Automation script to build and publish distribution packages for IT Support Panel.

.DESCRIPTION
    [PT-BR] Gera duas distribuições organizadas na pasta 'Distribuicao':
            1. 'Portavel': Executável único (Single-File, Self-Contained) independente para pendrives ('PainelTI-Portavel.exe').
            2. 'Padrao': Executável leve com DLLs separadas (Framework-Dependent).
    [EN]    Generates two organized distributions in the 'Distribuicao' directory:
            1. 'Portavel': Standalone single-file executable for flash drives ('PainelTI-Portavel.exe').
            2. 'Padrao': Standard framework-dependent build with companion DLLs.
#>

[CmdletBinding()]
param (
    [switch]$SkipClean
)

$ErrorActionPreference = "Stop"

# [PT-BR] Encerra eventuais processos ativos do painel para evitar conflito de arquivo em uso
# [EN]    Kill any running panel processes to prevent file lock conflicts
Write-Host "[1/5] Encerrando processos ativos..." -ForegroundColor Cyan
Stop-Process -Name "PainelSuporteTI" -Force -ErrorAction SilentlyContinue
Stop-Process -Name "PainelTI-Portavel" -Force -ErrorAction SilentlyContinue

$rootDir = $PSScriptRoot
$projectPath = Join-Path $rootDir "src\PainelSuporteTI\PainelSuporteTI.csproj"
$distDir = Join-Path $rootDir "Distribuicao"
$portavelDir = Join-Path $distDir "Portavel"
$padraoDir = Join-Path $distDir "Padrao"

# [PT-BR] Limpeza de pastas legadas e preparacao dos diretorios
# [EN]    Clean legacy folders and prepare directories
Write-Host "[2/5] Preparando diretorios em '$distDir'..." -ForegroundColor Cyan
if (-not $SkipClean) {
    if (Test-Path (Join-Path $rootDir "Publish")) { Remove-Item (Join-Path $rootDir "Publish") -Recurse -Force -ErrorAction SilentlyContinue }
    if (Test-Path (Join-Path $rootDir "Publish-Standalone")) { Remove-Item (Join-Path $rootDir "Publish-Standalone") -Recurse -Force -ErrorAction SilentlyContinue }
    if (Test-Path $portavelDir) { Remove-Item $portavelDir -Recurse -Force -ErrorAction SilentlyContinue }
    if (Test-Path $padraoDir) { Remove-Item $padraoDir -Recurse -Force -ErrorAction SilentlyContinue }
}

New-Item -ItemType Directory -Path $portavelDir -Force | Out-Null
New-Item -ItemType Directory -Path $padraoDir -Force | Out-Null

# [PT-BR] 3. Compilação da versão Portátil (Single-File / Self-Contained)
# [EN]    3. Build Portable version (Single-File / Self-Contained)
Write-Host "[3/5] Gerando versao Portavel (Single-File, win-x64)..." -ForegroundColor Yellow
dotnet publish $projectPath `
    -c Release `
    -r win-x64 `
    --self-contained true `
    -p:PublishSingleFile=true `
    -p:IncludeNativeLibrariesForSelfExtract=true `
    -o $portavelDir

$originalExe = Join-Path $portavelDir "PainelSuporteTI.exe"
$portavelExe = Join-Path $portavelDir "PainelTI-Portavel.exe"

if (Test-Path $originalExe) {
    Rename-Item -Path $originalExe -NewName "PainelTI-Portavel.exe" -Force
}

# [PT-BR] Remove arquivos .pdb de debug para deixar o pacote 100% limpo
# [EN]    Remove .pdb debug symbol files for a clean distribution package
Get-ChildItem -Path $portavelDir -Filter "*.pdb" | Remove-Item -Force -ErrorAction SilentlyContinue

# [PT-BR] 4. Compilação da versão Padrão (Framework-Dependent)
# [EN]    4. Build Standard version (Framework-Dependent)
Write-Host "[4/5] Gerando versao Padrao (Framework-Dependent)..." -ForegroundColor Yellow
dotnet publish $projectPath `
    -c Release `
    -o $padraoDir

# [PT-BR] 5. Resumo da distribuição gerada
# [EN]    5. Distribution summary
Write-Host ""
Write-Host "==========================================================" -ForegroundColor Green
Write-Host "  PACOTES DE DISTRIBUICAO GERADOS COM SUCESSO!" -ForegroundColor Green
Write-Host "==========================================================" -ForegroundColor Green

if (Test-Path $portavelExe) {
    $portavelSizeMb = [math]::Round((Get-Item $portavelExe).Length / 1MB, 2)
    Write-Host "[Portavel] $portavelExe ($portavelSizeMb MB)" -ForegroundColor White
}

Write-Host "[Padrao]   $padraoDir (Executavel e dependencias)" -ForegroundColor White
Write-Host "==========================================================" -ForegroundColor Green
