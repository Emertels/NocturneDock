# 🌌 Nocturne Dock — Dock Portátil & Minimalista para Windows

<p align="center">
  <b>🇧🇷 Português</b> | <a href="README.en.md">🇺🇸 English</a> | <a href="Changelog.html">🌐 Histórico em 12 idiomas</a>
</p>

[![Release](https://img.shields.io/badge/Release-v1.1.0-blue.svg)](https://github.com/Emertels/NocturneDock/releases)
[![Plataforma](https://img.shields.io/badge/Plataforma-Windows%2010%20%2F%2011%20%28x64%29-0078D6.svg)](https://www.microsoft.com/windows)
[![Framework](https://img.shields.io/badge/Framework-.NET%209%20%7C%20WPF-512BD4.svg)](https://dotnet.microsoft.com/)
[![Licença](https://img.shields.io/badge/Licença-MIT-brightgreen.svg)](LICENSE)
[![i18n](https://img.shields.io/badge/i18n-12%20Idiomas-success.svg)](#-suporte-multilíngue-12-idiomas)
[![Build](https://img.shields.io/badge/Build-Portable%20EXE-blueviolet.svg)](https://github.com/Emertels/NocturneDock/releases)

Um aplicativo desktop moderno, ultraleve, totalmente portátil e de alta personalização para Windows, desenvolvido em **C# / WPF (.NET 9)**. Projetado com estética escura elegante, suporte a múltiplos docks independentes, atalhos fixados, relógio digital, lixeira integrada, efeitos dinâmicos de cursor, backups automáticos versionados com manifesto e tradução nativa para **12 idiomas**.

<p align="center">
  <img src="assets/screenshots/nocturne-dock-showcase.jpg" alt="Nocturne Dock em Ação na Área de Trabalho com Múltiplos Docks" width="85%">
</p>

<p align="center">
  <img src="assets/screenshots/settings-general.png" alt="Configurações do Nocturne Dock" width="32%" />
  <img src="assets/screenshots/settings-about.png" alt="Sobre o Nocturne Dock" width="32%" />
  <img src="assets/screenshots/dock-context-menu.png" alt="Menu do Dock" width="32%" />
</p>

---

## 📋 Índice

1. [Sobre o Projeto](#-sobre-o-projeto)
2. [Principais Recursos](#-principais-recursos)
3. [Atalhos de Teclado e Gestos do Mouse](#-atalhos-de-teclado-e-gestos-do-mouse)
4. [Temas e Personalização Visual](#-temas-e-personalização-visual)
5. [Efeitos de Cursor e Animações](#-efeitos-de-cursor-e-animações)
6. [Suporte Multilíngue (12 Idiomas)](#-suporte-multilíngue-12-idiomas)
7. [Sistema de Backup e Restauração](#-sistema-de-backup-e-restauração)
8. [Configurações Padrão de Fábrica](#-configurações-padrão-de-fábrica)
9. [Como Executar (100% Portátil)](#-como-executar-100-portátil)
10. [Compilação e Desenvolvimento](#-compilação-e-desenvolvimento)
12. [Sobre o Autor](#-sobre-o-autor)

---

## 🌟 Sobre o Projeto

O **Nocturne Dock** foi criado para oferecer uma experiência de inicialização rápida, elegante e descomplicada no Windows. Ao contrário de docks pesados ou que exigem instaladores complexos e dependências em segundo plano, o Nocturne Dock roda como um único executável portátil, gravando suas preferências localmente e permitindo organizar sua área de trabalho de forma limpa e modular.

### 💡 Destaques

- **Zero Instalação:** Não polui o registro nem pastas do sistema; basta descompactar e usar.
- **Múltiplos Docks Simultâneos:** Crie barras independentes em bordas diferentes ou em monitores distintos.
- **Cabeçalhos Limpos & Modernos:** Janelas de configurações com fundo contínuo e área de arraste nativa, sem faixas cinzas legadas.
- **Privacidade & Segurança:** Backups com validação por hash e total isolamento local.

---

## ✨ Principais Recursos

- **📌 Atalhos Fixados & Arraste Fluido:**
  - Arraste arquivos, pastas, executáveis e atalhos da Área de Trabalho ou do Explorador diretamente para o Dock.
  - Prévia visual em tempo real mostrando a posição exata de inserção do atalho.
  - Reorganização intuitiva: ícones vizinhos deslizam suavemente para abrir espaço.
  - Seleção em lote através do botão **`+`** ou pelo menu de contexto.
- **🖥️ Suporte a Múltiplos Docks & Duplicação:**
  - Crie novos docks vazios ou duplique configurações e atalhos existentes com 1 clique.
  - Promoção automática: se o dock principal for fechado, o próximo dock assume o controle mantendo todas as preferências.
  - Nomenclatura contextual inteligente: identifica automaticamente a posição da barra (ex: *Dock principal · Superior/Inferior/Esquerda/Direita*).
- **🕒 Relógio Digital & 🗑️ Lixeira Integrados:**
  - Relógio digital com exibição opcional de segundos diretamente na barra.
  - Lixeira funcional com suporte a esvaziamento e abertura com 1 clique.
  - Remoção simplificada: basta arrastar o item para fora do dock.
- **🟢 Indicadores de Aplicativos em Execução:**
  - Quadrado arredondado verde: janela aberta ativa.
  - Traço amarelo: janela minimizada.
  - Ponto azul: processo em segundo plano ativo sem janela visível.
- **🪟 Propriedades Individuais de Ícone:**
  - Edite nome exibido, caminho do destino, argumentos, diretório de trabalho e modo de inicialização (*Normal*, *Minimizado*, *Maximizado*).
  - Seletor escuro integrado de ícones do Windows ou escolha de arquivo personalizado (`.ico`, `.png`, executáveis).
- **👁️ Controle Avançado de Legendas:**
  - Opacidade global das legendas e opacidades separadas para sombra, sublinhado, fundo e contorno.
  - Ajuste de fonte, tamanho (8 a 12 pt) e quebra de linha inteligente por palavra.
  - Suporte a legendas temporárias (ao passar o mouse) ou legendas fixas contínuas.
- **🛡️ Ocultação Automática Inteligente:**
  - Mantenha o dock oculto e visualize-o ao aproximar o cursor da borda.
  - Tempos de transição ajustáveis de exibição e recolhimento sem interferir na barra de tarefas.

---

## ⌨️ Atalhos de Teclado e Gestos do Mouse

| Ação | Como Executar |
| :--- | :--- |
| **Mover o Dock Livremente** | Mantenha `Ctrl + Shift` pressionado e arraste qualquer parte do dock. |
| **Encaixar na Borda da Tela** | Durante `Ctrl + Shift` + arraste, aproxime o dock a menos de 14 px da borda para ver a prévia de encaixe. |
| **Redimensionar Ícones e Barra** | Posicione o cursor sobre o Dock, segure `Ctrl` e use a **Roda do Mouse** (Scroll) para aumentar ou diminuir. |
| **Criar Atalho na Área de Trabalho** | Segure `Ctrl` e arraste um ícone do Dock para a Área de Trabalho (efeito de partículas na cor do tema). |
| **Remover Item do Dock** | Arraste o ícone ou separador para fora da superfície visível da barra e solte (efeito de fumaça). |
| **Reorganizar Itens** | Clique e arraste um ícone horizontal ou verticalmente para posicioná-lo entre outros itens. |
| **Propriedades & Personalização** | Clique com o **botão direito** sobre qualquer ícone ou separador para acessar opções detalhadas. |

---

## 🎨 Temas e Personalização Visual

O Nocturne Dock disponibiliza **7 temas escuros refinados** com paletas de cores balanceadas:

| Tema | Cor de Destaque | Estilo Visual |
| :--- | :---: | :--- |
| **Safira** | 🔵 Azul Safira | Tema padrão moderno e sóbrio com realces cianos suaves. |
| **Floresta** | 🟢 Verde Esmeralda | Tons naturais e orgânicos de alta visibilidade. |
| **Ametista** | 🟣 Púrpura Profundo | Visual futurista e misterioso com brilho violeta. |
| **Âmbar** | 🟠 Laranja Dourado | Cores quentes que oferecem conforto visual noturno. |
| **Rubi** | 🔴 Vermelho Rubi | Destaques intensos de alta energia e contraste. |
| **Quartzo Rosa** | 🌸 Rosa Magenta | Elegante e vibrante com iluminação suave. |
| **Citrino** | 🟡 Amarelo Solar | Iluminação dourada com máxima legibilidade. |

- **Formatos de Borda:** Selecione entre formato de **Pílula** (extremidades totalmente circulares), **Retângulo Suave** ou **Retângulo Compacto**.
- **Opacidade & Transparência:** Ajuste independente da transparência da superfície da barra (0% a 100%) e visibilidade da borda translúcida.

---

## ✨ Efeitos de Cursor e Animações

- **Nenhum:** Ícones mantêm tamanho e iluminação estáticos padrão.
- **Ampliação Bolha:** Aumenta suavemente o ícone sob o mouse e os ícones vizinhos com transição progressiva.
- **Brilho sob o Cursor:** Projeta uma aura translúcida na cor do tema ao redor do ícone focado.
- **Brilho + Ampliação Bolha:** Combina a ampliação dinâmica com iluminação focal.
- **Destacar Ícone sob o Cursor:** Suaviza e reduz a opacidade dos itens em repouso para dar ênfase total ao item selecionado.

---

## 🌐 Suporte Multilíngue (12 Idiomas)

A interface completa, menus de contexto, propriedades e mensagens de sistema foram localizados nativamente para **12 idiomas**:

| Idioma | Código | Status |
| :--- | :---: | :---: |
| 🇧🇷 **Português (Brasil)** | `pt-BR` | ✅ Tradução Completa |
| 🇵🇹 **Português (Portugal)** | `pt-PT` | ✅ Tradução Completa |
| 🇺🇸 **English** | `en` | ✅ Tradução Completa |
| 🇪🇸 **Español** | `es` | ✅ Tradução Completa |
| 🇫🇷 **Français** | `fr` | ✅ Tradução Completa |
| 🇩🇪 **Deutsch** | `de` | ✅ Tradução Completa |
| 🇮🇹 **Italiano** | `it` | ✅ Tradução Completa |
| 🇯🇵 **日本語** | `ja` | ✅ Tradução Completa |
| 🇨🇳 **简体中文** | `zh-CN` | ✅ Tradução Completa |
| 🇷🇺 **Русский** | `ru` | ✅ Tradução Completa |
| 🇰🇷 **한국어** | `ko` | ✅ Tradução Completa |
| 🇮🇳 **हिन्दी** | `hi` | ✅ Tradução Completa |

O idioma compatível com o Windows é detectado automaticamente na primeira execução. Qualquer alteração feita pelo usuário na aba **Geral** é salva de forma persistente.

---

## 💾 Sistema de Backup e Restauração

- **Exportação Completa em ZIP:** Salva todos os docks, itens, preferências, estilos, fontes, atalhos em cache e ícones personalizados (convertidos em PNG na pasta `IconAssets/`).
- **Manifesto Versionado (v3) com Hash SHA:** Garante a integridade de todos os dados salvos antes de restaurar, revertendo modificações caso qualquer arquivo esteja corrompido.
- **Agendamento Automático:** Configure backups automáticos diários ou mensais no horário desejado, com retenção programável (ex: manter as últimas 10 cópias).
- **Restauração Seletiva:** Restaure apenas o Dock atual ou todos os docks simultaneamente.

---

## ⚙️ Configurações Padrão de Fábrica

Ao criar um novo dock ou selecionar **Restaurar configurações originais**, o padrão oficial carregado inclui:

- **Geral:** Iniciar com o Windows ativado, indicadores de execução ativos, botão `+` e botão de configurações ativos, relógio com segundos ligado, lixeira desativada, inicialização oculta desativada.
- **Ícones:** Tamanho padrão de 34 px, opacidade 100%, qualidade alta, efeito **Brilho + ampliação bolha** (escala 2×, transição 500 ms).
- **Posição:** Borda superior centralizada (deslocamento 0%, compensação de -5 px).
- **Estilo:** Tema Safira, retângulo compacto, opacidade 20%, borda suave a 1%, legendas temporárias em Arial Negrito (~10 pt).
- **Backups:** Automáticos diariamente às 12:00, salvando todos os docks com retenção de 10 cópias em `Backups/`.

### ✨ Novidades da versão 1.1.0

- **Inicialização sem flash fantasma:** A janela inicia invisível (`Opacity="0"` / botões de ação ocultos) até concluir o carregamento do perfil, renderização dos ícones e posicionamento final, eliminando o aparecimento rápido dos ícones `⚙` e `＋` flutuando na área de trabalho.
- **Inicialização mais rápida e precisa:** Migrações do perfil agrupadas em uma única gravação, eliminação da renderização duplicada na abertura, carregamento adiado dos docks secundários e reconciliação de identidade que só regrava arquivos quando há alteração real.
- **Cache de ícones e atalhos:** Ícones extraídos (`GetAppIcon`), imagens (`GetImage`) e destinos `.lnk` (`ResolveShortcutTarget`) passam a usar cache em memória validado pela data de modificação do arquivo.
- **Menos uso de CPU em segundo plano:** `RefreshRunningIndicators` protegido contra reentrância e reduzido para atualização a cada 2 segundos; detecção de segunda instância migrada de polling (`200 ms`) para `ThreadPool.RegisterWaitForSingleObject` instantâneo.

---

## 📦 Como Executar (100% Portátil)

1. Acesse a página oficial de [Releases](https://github.com/Emertels/NocturneDock/releases).
2. Baixe o pacote portátil `NocturneDock-1.1.0-win-x64.zip`.
3. Extraia o conteúdo em uma pasta de sua preferência (ex: `C:\Programas\NocturneDock` ou em um Pen Drive).
4. Execute `NocturneDock.exe`.
5. Pronto! O aplicativo é totalmente autocontido e não requer a instalação prévia de runtimes adicionais do .NET.

---

## 🛠️ Compilação e Desenvolvimento

Para compilar o código-fonte manualmente:

1. Certifique-se de ter o [.NET 9 SDK](https://dotnet.microsoft.com/) instalado no Windows.
2. Clone o repositório:
   ```bash
   git clone https://github.com/Emertels/NocturneDock.git
   cd NocturneDock
   ```
3. Compile em modo Release:
   ```powershell
   dotnet build NocturneDock.csproj -c Release
   ```
4. Para gerar o executável portátil autônomo de arquivo único:
   ```powershell
   dotnet publish NocturneDock.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -o portable
   ```

Instruções técnicas para desenvolvedores e agentes de IA: [Português (Brasil)](AGENTS.md) · [English](AGENTS.en.md).

---


## 👨‍💻 Sobre o Autor

Desenvolvido e mantido por **Emerson Teles** (conhecido na comunidade como **Emertels**).

Entusiasta de tecnologia, informática, jogos, manutenção de sistemas e tradução/localização de softwares para Português do Brasil (PT-BR). Desenvolvedor focado em utilitários práticos, ferramentas de produtividade, automação inteligente em PowerShell e soluções completas de localização técnica que aproximam ferramentas modernas do público brasileiro.

### 🛠️ Projetos & Contribuições

- [AI-Chat-Vault](https://github.com/Emertels/AI-Chat-Vault) — Backup portátil e recuperação de conversas locais de 20+ ferramentas e assistentes de IA.
- [Antigravity — Tradução PT-BR](https://github.com/Emertels/Antigravity-Traducao-PTBR) — Localização completa do Antigravity para Português do Brasil.
- [Codex Router — Tradução PT-BR](https://github.com/Emertels/CodexRouter-Traducao-PTBR) — Pacote de tradução e localização do Codex Router Control Center em PT-BR.
- [Cursor AI — Tradução PT-BR](https://github.com/Emertels/Cursor-Traducao-PTBR) — Localização completa e profunda do Cursor AI para Português do Brasil.
- [Devin AI — Tradução PT-BR](https://github.com/Emertels/Devin-Traducao-PTBR) — Tradução e localização completa do Devin Desktop para Português do Brasil.
- [GPU Tweak III — Tradução PT-BR](https://github.com/Emertels/GPU-Tweak-III-Traducao-PTBR) — Tradução em português brasileiro e instalador automatizado para ASUS GPU Tweak III.
- [ICSee Desktop Viewer](https://github.com/Emertels/ICSee-Desktop-Viewer) — Aplicativo desktop moderno e portátil para visualização e controle de câmeras ICSee e ONVIF no Windows.
- [Microsoft Photos Fix](https://github.com/Emertels/Microsoft-Photos-Fix) — Solução definitiva em PowerShell e C# para rota de inicialização rápida e visualização no app Fotos do Windows.
- [Nocturne Dock](https://github.com/Emertels/NocturneDock) — Dock moderno, portátil e minimalista para Windows com múltiplos docks independentes.
- [PSBBN-Translator](https://github.com/Emertels/PSBBN-Translator) — Suíte corporativa de tradução e localização para o PSBBN Definitive Project (PlayStation 2) em 40 idiomas.
- [Silent Hill 4: The Room — Tradução PT-BR](https://github.com/Emertels/Silent-Hill-4-The-Room-Traducao-PTBR) — Tradução completa e definitiva em português brasileiro para PC.
- [Silent Hill: Homecoming — Tradução PT-BR](https://github.com/Emertels/Silent-Hill-Homecoming-Traducao-PTBR) — Tradução e revisão completa do jogo para PC em português brasileiro.
- [Suite-Emuladores](https://github.com/Emertels/Suite-Emuladores) — Suíte inteligente em PowerShell para download e atualização autônoma de 56 emuladores e frontends no Windows.
- [Xbox 360 Controller Calibration Tool](https://github.com/Emertels/Xbox-360-Controller-Calibration-Tool) — Ferramenta profissional para calibração avançada de controles Xbox 360 no Windows.
- [ZCode — Tradução PT-BR](https://github.com/Emertels/ZCode-Traducao-PTBR) — Tradução e localização completa do ZCode Desktop para Português do Brasil.

### 🌐 Conecte-se comigo & Comunidades Oficiais

<div align="left">

[![GitHub](https://img.shields.io/badge/GitHub-Emertels-181717?style=for-the-badge&logo=github&logoColor=white)](https://github.com/emertels)
[![Website](https://img.shields.io/badge/Website-Emerson_Teles-0070F3?style=for-the-badge&logo=googlechrome&logoColor=white)](https://emertels.github.io)
[![Discord](https://img.shields.io/badge/Discord-Emertels%20Server-5865F2?style=for-the-badge&logo=discord&logoColor=white)](https://emertels.github.io/discord)
[![X / Twitter](https://img.shields.io/badge/X_Twitter-@emertels-000000?style=for-the-badge&logo=x&logoColor=white)](https://x.com/emertels)
[![YouTube](https://img.shields.io/badge/YouTube-Emerson_Teles-FF0000?style=for-the-badge&logo=youtube&logoColor=white)](https://www.youtube.com/@emersonteles2379)
[![Telegram](https://img.shields.io/badge/Telegram-Aplicativos%20Mods-2CA5E0?style=for-the-badge&logo=telegram&logoColor=white)](https://t.me/apksmodsandroid)
[![Ko-fi](https://img.shields.io/badge/Ko--fi-Apoiar%20Projeto-FF5E5B?style=for-the-badge&logo=kofi&logoColor=white)](https://ko-fi.com/emertels)

</div>
