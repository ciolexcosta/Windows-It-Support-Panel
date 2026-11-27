# Windows IT Support Panel (Painel de Suporte TI)

[![Release](https://img.shields.io/github/v/release/ciolexcosta/Windows-It-Support-Panel?label=Release&color=success)](https://github.com/ciolexcosta/Windows-It-Support-Panel/releases/tag/v2.0)
[![.NET](https://img.shields.io/badge/.NET-8.0-blue.svg)](https://dotnet.microsoft.com/)
[![Language](https://img.shields.io/badge/Language-100%25%20C%23%20%2F%20WPF-blue.svg)]()
[![Status](https://img.shields.io/badge/Status-Learning%20Project%20%2F%20WIP-orange.svg)]()

> ### 📦 Direct Download / Download Direto (v2.0)
> [![Download Portable](https://img.shields.io/badge/Download-PainelTI--Portavel.exe-2ea44f?style=for-the-badge&logo=windows)](https://github.com/ciolexcosta/Windows-It-Support-Panel/releases/download/v2.0/PainelTI-Portavel.exe)  
> **[⬇️ Clique aqui para baixar o executável portátil (PainelTI-Portavel.exe)](https://github.com/ciolexcosta/Windows-It-Support-Panel/releases/download/v2.0/PainelTI-Portavel.exe)**  
> *100% Self-Contained single-file executable. Runs immediately on any Windows 10/11 PC without installing .NET or running setup.*  
> *Versão de arquivo único portátil. Roda imediatamente em qualquer Windows 10/11 sem precisar instalar nada.*  
> 🔗 [Ver Detalhes da Release v2.0 no GitHub](https://github.com/ciolexcosta/Windows-It-Support-Panel/releases/tag/v2.0)

> **Navigation / Navegação:**  
> 🇺🇸 [English Version](#-english-version) | 🇧🇷 [Versão em Português](#-versão-em-português)

---

## 🇺🇸 English Version

### ⚠️ Disclaimer & Educational Purpose
This repository is an **educational and learning study project** (*Work-In-Progress*). It is not an officially finalized or commercial enterprise tool, but an experimental project developed to study:
- Porting legacy Windows administrative IT support routines into a **100% modern C# / WPF (.NET 8)** desktop application.
- Real-time command streaming and asynchronous execution with cancellation support.
- Direct hardware telemetry queries via native WMI/CIM.
- Dynamic runtime bilingual localization (Portuguese & English) with fully commented source code in both languages.

### 👏 Credits & Inspiration
This project is inspired by the original **Painel de Suporte TI** CLI concept created by **Davi Moraes** ([@davimoraes-tech](https://github.com/davimoraes-tech) - [davimoraes-tech/painel-suporte-ti](https://github.com/davimoraes-tech/painel-suporte-ti)).  
The administrative workflow ideas (active user temp cleanup, print spooler unclogging, network stack reinitialization and M365 diagnostics) were originally conceived by him. All foundational credit for the original routines belongs to the author.

---

### 🌟 New Features & Innovations Added Beyond the Original Project

While the original concept was a linear terminal-based PowerShell script, this project completely re-architects and expands the experience into an enterprise-grade desktop tool with the following exclusive additions:

1. **🖥️ Native Desktop Graphical Interface (100% C# / WPF on .NET 8):**
   - Replaced PowerShell console menus with an interactive, responsive Windows 11 Dark Fluent desktop UI with zero console flashes.
2. **🌐 Real-Time Bilingual System (PT-BR / EN):**
   - Full runtime localization toggling all menus, action cards, descriptions, status badges, and terminal logs between Portuguese and English with one click.
   - 100% of the C# and XAML codebase is documented with bilingual comments (`[PT-BR]` and `[EN]`).
3. **🚀 Complete Windows Startup Applications Manager:**
   - Deep inspection across Registry (`HKCU`, `HKLM`, 64-bit and 32-bit `Wow6432Node\...\Run`) and User/Common Startup Folders.
   - Non-destructive toggle to enable/disable items without losing original launch commands or arguments.
   - Automatic detection of orphaned entries (uninstalled software remnants).
   - "Locate in Explorer" shortcut and permanent deletion options.
4. **⚙️ Windows & Non-Windows Services Manager (msconfig-style):**
   - Asynchronous WMI query of all services (`Win32_Service`) without UI freezes.
   - **"Hide Microsoft Services"** smart filter to isolate and inspect third-party services (e.g. AnyDesk, Google Update, Steam, Docker).
   - Filter by startup mode (*Automatic / Starts with OS*, *Running*, or *All*).
   - Real-time instant search by service name, title, or executable path.
   - Direct Start / Stop controls and startup mode toggles (Automatic <-> Disabled) via `sc.exe`.
5. **🧹 Extended Browser & Windows Update Cache Cleanups:**
   - Safe browser cache cleaner for Google Chrome, Microsoft Edge, and Mozilla Firefox (cleans gigabytes of cached media/scripts without logging out active accounts or losing bookmarks).
   - `C:\Windows\SoftwareDistribution\Download` purge with safe `wuauserv` service stop/restart to resolve stuck Windows Updates.
6. **📟 Asynchronous Streaming Terminal with Cancellation:**
   - Live real-time output console with auto-scroll and status indicators.
   - Safe abort button (`⏹️ Interromper`) powered by `CancellationTokenSource` allowing technicians to safely terminate hanging commands.
7. **⚡ Zero-Dependency Direct Launcher (`RunPanel.bat`):**
   - Direct launcher that starts the application with administrator privileges without requiring manual PowerShell execution policy modifications.

---

### 🚀 Features & Modules

* **Dark Fluent Interface:** Modern, clean UI inspired by Windows 11 Fluent Design principles.
* **Real-time Bilingual Toggle:** Switch between **English (EN)** and **Portuguese (PT)** on-the-fly across the entire application and terminal messages.
* **WMI Hardware Telemetry Dashboard:** Automatic detection of computer model, serial, Windows version, CPU specs, RAM usage percentage, Disk C: capacity, and active logged-in user.
* **Streaming Terminal Console:** Line-by-line live output with auto-scrolling, status indicators, and safe execution cancellation (`CancellationTokenSource`).
* **Integrated Modules:**
  * 🧹 **Maintenance & Disk:** Safe temporary files purge (Windows + AppData), `cleanmgr` launcher, SFC system file repairs, DISM cloud health restoration, online CHKDSK scans, and physical SMART drive metrics.
  * 🌐 **Browsers & Update Cache:** Clean Google Chrome, Microsoft Edge, and Mozilla Firefox cache without losing logins or bookmarks, plus `SoftwareDistribution\Download` purge to fix stuck Windows Updates.
  * 🚀 **Windows Startup Manager:** Inspect and control programs set to run at boot (Registry HKCU, HKLM, Wow6432Node, and Startup Folders). Safe enable/disable toggle, orphaned entry detection, and folder navigation.
  * ⚙️ **System Services Manager:** Monitor background services with a smart "Hide Microsoft Services" filter (msconfig style), live text search, filter by automatic startup or active state, start/stop services, and toggle startup between Automatic and Disabled.
  * 🌐 **Network & Connectivity:** Full IP, Winsock and DNS client reset, connectivity test suite (Gateway, Internet, DNS, M365, Teams), and quick access to `ncpa.cpl`.
  * 🖨️ **Printing & Spooler:** Clear stuck print queues with safe spooler restart, list installed printers, and open Printers settings.
  * 🩺 **Hardware Diagnostics:** Detailed motherboard, RAM sticks (clock/slots), GPU specification report (exported to `.txt`), and top 10 memory-consuming processes.
  * 🔧 **Drivers & Updates:** Scan Plug & Play devices for missing or faulty drivers, update drivers via Windows Update API, export third-party driver backups, and open `devmgmt.msc`.
  * ☁️ **Microsoft 365 & Teams:** Query Entra ID / Intune join status (`dsregcmd /status`), trigger Intune policy sync (`PushLaunch`), and clear corrupted Teams cache.
  * 📝 **Local Audit Logging:** Persistent operator action history logged to `C:\ProgramData\PainelTI\painel.log`.

---

### 📂 Repository Structure

```text
Windows-It-Support-Panel/
├── src/
│   └── PainelSuporteTI/              # 100% C# / WPF Application (.NET 8)
│       ├── Models/                   # Telemetry data models
│       ├── Services/                 # WMI diagnostics, execution runner & i18n
│       ├── App.xaml                  # Dark Fluent themes
│       ├── MainWindow.xaml           # Modern visual UI
│       └── PainelSuporteTI.csproj    # Project & UAC administrator manifest
│
├── RunPanel.bat                      # Direct one-click launcher
├── build-distribuicao.ps1            # Distribution packaging automation script
├── Windows-It-Support-Panel.sln      # Visual Studio 2022 Solution
├── Windows-It-Support-Panel.slnx     # Modern XML Solution format
├── .gitattributes                    # GitHub language stats mapper
└── .gitignore
```

---

### 🚀 How to Run

1. **Portable Standalone Executable (No setup required):**  
   Download the latest pre-compiled binary: **[PainelTI-Portavel.exe](https://github.com/ciolexcosta/Windows-It-Support-Panel/releases/download/v2.0/PainelTI-Portavel.exe)**. Double-click to run directly from anywhere (including USB thumbdrives).
2. **Via Direct Launcher (From Source):**  
   Double-click `RunPanel.bat` in the root folder to compile and launch the application immediately.
3. **Via Visual Studio:**  
   Open `Windows-It-Support-Panel.sln` in Visual Studio 2022 and press `F5`.
4. **Generate Distribution Packages:**  
   Run `.\build-distribuicao.ps1` in PowerShell to generate both Portable and Standard releases in `Distribuicao/`.

---

## 🇧🇷 Versão em Português

### ⚠️ Aviso e Propósito Educacional
Este repositório é um **projeto experimental de estudos e aprendizado** (*Work-In-Progress*). Não se trata de uma ferramenta comercial finalizada, mas de um estudo prático focado em:
- Migrar rotinas administrativas legadas de suporte no Windows para um aplicativo desktop moderno **100% em C# / WPF (.NET 8)**.
- Execução assíncrona com streaming de saída de terminal em tempo real e cancelamento seguro.
- Leitura direta de telemetria de hardware via WMI/CIM.
- Suporte bilíngue em tempo de execução (PT-BR / EN) com código-fonte amplamente comentado em ambos os idiomas.

### 👏 Créditos e Reconhecimento
Este projeto foi inspirado no conceito original do **Painel de Suporte TI** desenvolvido por **Davi Moraes** ([@davimoraes-tech](https://github.com/davimoraes-tech) - [davimoraes-tech/painel-suporte-ti](https://github.com/davimoraes-tech/painel-suporte-ti)).  
A concepção da lógica operacional de suporte (limpeza de temporários no perfil ativo do usuário, destravamento de spooler, reset de pilha IP/Winsock e diagnósticos de M365/Intune) foi originalmente idealizada por ele. Todos os créditos pela inspiração das rotinas pertencem ao autor.

---

### 🌟 Novas Funcionalidades e Diferenciais Além do Original

Enquanto o conceito original era um script de console linear em PowerShell, este projeto reescreveu e expandiu totalmente a experiência para um aplicativo desktop profissional, trazendo com exclusividade:

1. **🖥️ Interface Gráfica Desktop Nativa (100% C# / WPF em .NET 8):**
   - Substituição dos menus em terminal de texto por uma interface visual moderna no padrão Windows 11 Dark Fluent, com navegação lateral por abas e cartões de ação com feedback instantâneo.
2. **🌐 Sistema Bilíngue em Tempo Real (PT-BR / EN):**
   - Alternância de idioma com um clique em tempo de execução: traduz 100% dos textos, botões, cards informativos e mensagens do terminal.
   - Código-fonte 100% comentado de forma bilíngue (`[PT-BR]` e `[EN]`).
3. **🚀 Gerenciador Completo de Programas de Inicialização (Startup Manager):**
   - Varredura profunda no Registro do Windows (`HKCU`, `HKLM`, 64-bit e 32-bit `Wow6432Node\...\Run`) e nas pastas Inicializar do Usuário e Global.
   - Desativação e ativação não destrutiva (mantém caminhos e argumentos originais intactos).
   - Detecção automática de entradas órfãs (resíduos de softwares desinstalados).
   - Botão para abrir o local no Windows Explorer e opção de exclusão definitiva de entradas órfãs.
4. **⚙️ Gerenciador de Serviços do Sistema (Windows & Terceiros):**
   - Consulta assíncrona de serviços via WMI (`Win32_Service`) sem congelamentos na UI.
   - Filtro inteligente **"Ocultar serviços da Microsoft"** (estilo msconfig) para auditar rapidamente softwares de terceiros (AnyDesk, Google Update, Steam, Docker, MySQL, etc.).
   - Filtro por serviços com inicialização automática (com o SO), em execução ou todos.
   - Campo de busca instantânea por nome amigável, ID técnico ou caminho do executável.
   - Ações diretas de Iniciar/Parar e habilitar/desabilitar inicialização automática via `sc.exe`.
5. **🧹 Limpezas Estendidas de Navegadores & Cache do Windows Update:**
   - Limpeza profunda e segura de cache do Google Chrome, Microsoft Edge e Mozilla Firefox (libera gigabytes sem deslogar contas, senhas salvas ou favoritos).
   - Esvaziamento seguro de `C:\Windows\SoftwareDistribution\Download` com parada e reinício do serviço de update para desobstruir downloads corrompidos do Windows Update.
6. **📟 Terminal com Streaming em Tempo Real e Cancelamento Assíncrono:**
   - Visualização da saída linha por linha com auto-scroll e indicadores visuais de status.
   - Botão de cancelamento seguro (`⏹️ Interromper`) via `CancellationTokenSource`, permitindo que o técnico interrompa rotinas lentas ou travadas com segurança.
7. **⚡ Inicializador Direto sem Dependências (`RunPanel.bat`):**
   - Launcher em um clique com elevação administrativa automática, dispensando ajustes manuais de ExecutionPolicy no PowerShell.

---

### ⚡ Como Executar

1. **Executável Portátil (Recomendado para usuários e técnicos):**  
   Baixe o executável pré-compilado: **[PainelTI-Portavel.exe](https://github.com/ciolexcosta/Windows-It-Support-Panel/releases/download/v2.0/PainelTI-Portavel.exe)**. Dê dois cliques para rodar direto de qualquer pasta ou pendrive, sem precisar instalar o .NET ou configurar nada.
2. **Pelo Inicializador Direto (A partir do código-fonte):**  
   Dê um duplo clique em `RunPanel.bat` na raiz para compilar e iniciar a aplicação visual instantaneamente.
3. **Pelo Visual Studio:**  
   Abra `Windows-It-Support-Panel.sln` no Visual Studio 2022 e pressione `F5`.
4. **Gerar Pacotes de Distribuição:**  
   Execute `.\build-distribuicao.ps1` no PowerShell para recriar as versões Portátil e Padrão na pasta `Distribuicao/`.

---

### 🛠️ Funcionalidades Implementadas

* **Design Dark Fluent:** Visual moderno e limpo inspirado no Windows 11 Fluent Design.
* **Bilíngue em Tempo Real:** Botão no topo para alternar entre **Português (PT)** e **Inglês (EN)** instantaneamente em toda a interface e mensagens do terminal.
* **Dashboard com Telemetria WMI:** Identificação da estação, processador, consumo de RAM, integridade do Disco C: e detecção do usuário ativo logado.
* **Terminal com Streaming:** Exibição linha por linha em tempo real da saída de rotinas demoradas (`sfc`, `dism`, drivers) com botão de cancelamento seguro (`CancellationTokenSource`).
* **Rotinas Integradas:**
  * 🧹 **Manutenção & Disco:** Limpeza de arquivos temporários (Windows + AppData do usuário), `cleanmgr`, reparo SFC, restauração de imagem DISM, CHKDSK online e SMART dos discos.
  * 🌐 **Navegadores & Cache de Atualizações:** Limpeza segura de cache do Google Chrome, Microsoft Edge e Mozilla Firefox (sem perder logins nem favoritos) e esvaziamento da pasta `SoftwareDistribution\Download` para destravar o Windows Update.
  * 🚀 **Gerenciador de Inicialização (Startup):** Visualização e controle de programas que iniciam com o Windows (Registro HKCU, HKLM, Wow6432Node e Pastas Inicializar). Alternância segura (ativar/desativar), detecção de arquivos órfãos (restos de desinstalação) e atalho para abrir pasta no Explorer.
  * ⚙️ **Gerenciador de Serviços do Sistema:** Controle completo de serviços em segundo plano com filtro inteligente estilo msconfig (*"Ocultar serviços da Microsoft"* para isolar softwares de terceiros), busca textual dinâmica em tempo real, filtro por início com o SO (automático) e botões para iniciar/parar e habilitar/desabilitar serviços.
  * 🌐 **Rede & Conectividade:** Reset de TCP/IP, Winsock e DNS, testes de conectividade (Gateway, Internet, DNS, M365, Teams) e atalho para `ncpa.cpl`.
  * 🖨️ **Impressão & Spooler:** Limpeza de fila travada com reinicialização segura do Spooler e listagem de impressoras instaladas.
  * 🩺 **Diagnóstico de Hardware:** Ficha técnica detalhada por pente de RAM/GPU (exporta relatório `.txt`) e análise do Top 10 processos por consumo de memória.
  * 🔧 **Drivers & Updates:** Detecção de erros no Gerenciador de Dispositivos, atualização via Windows Update COM API e backup de drivers de terceiros.
  * ☁️ **Microsoft 365 & Teams:** Status de adesão corporativa (`dsregcmd`), sincronização forçada de políticas Intune e limpeza de cache do Teams.
  * 📝 **Auditoria Local:** Gravação persistente de histórico em `C:\ProgramData\PainelTI\painel.log`.
