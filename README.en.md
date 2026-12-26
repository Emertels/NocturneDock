# 🌌 Nocturne Dock — Portable & Minimalist Dock for Windows

<p align="center">
  <a href="README.md">🇧🇷 Português</a> | <b>🇺🇸 English</b> | <a href="Changelog.html">🌐 Changelog in 12 languages</a>
</p>

[![Release](https://img.shields.io/badge/Release-v1.1.0-blue.svg)](https://github.com/Emertels/NocturneDock/releases)
[![Platform](https://img.shields.io/badge/Platform-Windows%2010%20%2F%2011%20%28x64%29-0078D6.svg)](https://www.microsoft.com/windows)
[![Framework](https://img.shields.io/badge/Framework-.NET%209%20%7C%20WPF-512BD4.svg)](https://dotnet.microsoft.com/)
[![License](https://img.shields.io/badge/License-MIT-brightgreen.svg)](LICENSE)
[![i18n](https://img.shields.io/badge/i18n-12%20Languages-success.svg)](#-native-multilingual-support-12-languages)
[![Build](https://img.shields.io/badge/Build-Portable%20EXE-blueviolet.svg)](https://github.com/Emertels/NocturneDock/releases)

A modern, lightweight, fully portable, and highly customizable desktop dock for Windows, built with **C# / WPF (.NET 9)**. Designed with an elegant dark aesthetic, multi-dock support, pinned shortcuts, digital clock, integrated recycle bin, dynamic cursor effects, SHA-validated manifest backups, and native translation into **12 languages**.

<p align="center">
  <img src="assets/screenshots/nocturne-dock-showcase.jpg" alt="Nocturne Dock Desktop Showcase with Multi-Dock Setup" width="85%">
</p>

<p align="center">
  <img src="assets/screenshots/settings-general.png" alt="Nocturne Dock settings" width="32%" />
  <img src="assets/screenshots/settings-about.png" alt="About Nocturne Dock" width="32%" />
  <img src="assets/screenshots/dock-context-menu.png" alt="Dock context menu" width="32%" />
</p>

---

## 📋 Table of Contents

1. [About the Project](#-about-the-project)
2. [Key Features](#-key-features)
3. [Keyboard Shortcuts and Mouse Gestures](#-keyboard-shortcuts-and-mouse-gestures)
4. [Themes and Visual Customization](#-themes-and-visual-customization)
5. [Cursor Effects and Animations](#-cursor-effects-and-animations)
6. [Native Multilingual Support (12 Languages)](#-native-multilingual-support-12-languages)
7. [Backup and Profile Restoration](#-backup-and-profile-restoration)
8. [Factory Default Settings](#-factory-default-settings)
9. [How to Run (100% Portable)](#-how-to-run-100-portable)
10. [Build and Development](#-build-and-development)
11. [License](#-license)
12. [About the Author](#-about-the-author)

---

## 🌟 About the Project

**Nocturne Dock** was crafted to provide a fast, refined, and clutter-free application launching experience on Windows. Unlike bloated dock alternatives that require heavy background services, registry pollution, or complex installers, Nocturne Dock runs as a single self-contained portable executable, storing its preferences locally and allowing you to organize your workspace cleanly and modularly.

### 💡 Highlights

- **Zero Installation:** No registry pollution or system folder tampering; simply extract and run.
- **Multiple Simultaneous Docks:** Create independent bars across different screen edges or multiple monitors.
- **Modern Clean Headers:** Configuration windows with seamless unified dark backgrounds and native drag areas.
- **Privacy & Reliability:** Backups with SHA-hash validation and complete local offline execution.

---

## ✨ Key Features

- **📌 Pinned Shortcuts & Smooth Drag-and-Drop:**
  - Drag files, folders, executables, and desktop shortcuts directly onto the dock.
  - Real-time insertion marker showing the exact position for placement.
  - Intuitive reordering: neighbor icons slide aside smoothly to make room.
  - Batch selection via the **`+`** button or the context menu.
- **🖥️ Multi-Dock Management & Duplication:**
  - Spawn fresh docks with default settings or duplicate active docks with 1 click.
  - Automatic promotion: if the primary dock is closed, another dock assumes primary status while preserving all preferences.
  - Contextual edge naming (e.g. *Main dock · Top/Bottom/Left/Right*).
- **🕒 Digital Clock & 🗑️ Integrated Recycle Bin:**
  - Digital clock widget with optional seconds toggle directly on the bar.
  - Fully functional Recycle Bin supporting instant open and 1-click empty.
  - Drag-to-remove: drag either item off the dock surface to remove it easily.
- **🟢 Active Application State Indicators:**
  - Green rounded square: active open window.
  - Yellow dash: minimized window.
  - Blue dot: background process running without a visible window.
- **🪟 Individual Icon Properties:**
  - Edit display title, target path, launch arguments, working directory, and window state (*Normal*, *Minimized*, *Maximized*).
  - Integrated Windows dark icon picker or custom image file selection (`.ico`, `.png`, executables).
- **👁️ Comprehensive Caption Controls:**
  - Master caption opacity slider plus independent controls for shadow, underline, background fill, and background outline.
  - Font family, size scaling (8 to 12 pt), and smart word-wrapping.
  - Choose between hover tooltips or persistent fixed captions.
- **🛡️ Smart Auto-Hide:**
  - Keep the dock hidden until cursor approaches the screen edge.
  - Configurable show/hide transition delays that respect the Windows taskbar.

---

## ⌨️ Keyboard Shortcuts and Mouse Gestures

| Action | How to Execute |
| :--- | :--- |
| **Move Dock Anywhere** | Hold `Ctrl + Shift` and drag any part of the dock surface. |
| **Snap to Screen Edge** | While holding `Ctrl + Shift` and dragging, move within 14 px of an edge to see the snap preview. |
| **Resize Icons and Dock** | Hover over the dock, hold `Ctrl`, and use the **Mouse Wheel** (Scroll) to scale up or down. |
| **Create Desktop Shortcut** | Hold `Ctrl` and drag an icon from the dock onto the Desktop (theme particle effect). |
| **Remove Item from Dock** | Drag the icon or separator off the visible surface and release (smoke effect). |
| **Reorder Items** | Click and drag an icon horizontally or vertically to slide it between other items. |
| **Properties & Context Menu** | **Right-click** on any icon, separator, or blank area to open detailed options. |

---

## 🎨 Themes and Visual Customization

Nocturne Dock comes with **7 refined dark themes** featuring carefully balanced color palettes:

| Theme | Accent Color | Visual Style |
| :--- | :---: | :--- |
| **Sapphire** | 🔵 Sapphire Blue | Modern default theme with smooth cyan accents. |
| **Forest** | 🟢 Emerald Green | High-visibility organic nature tones. |
| **Amethyst** | 🟣 Deep Violet | Futuristic aesthetic with a violet glow. |
| **Amber** | 🟠 Warm Amber | Relaxing warm tones for night-time comfort. |
| **Ruby** | 🔴 Ruby Red | High-contrast energetic highlights. |
| **Rose Quartz** | 🌸 Rose Magenta | Elegant and vibrant with soft radiance. |
| **Citrine** | 🟡 Solar Gold | Golden lighting with crisp contrast. |

- **Dock Shape:** Choose between **Pill** (fully rounded ends), **Soft Rectangle**, or **Compact Rectangle**.
- **Opacity & Surface:** Independent adjustments for bar background transparency (0% to 100%) and translucent border visibility.

---

## ✨ Cursor Effects and Animations

- **None:** Icons stay at their default size with static lighting.
- **Bubble Magnification:** Smoothly enlarges the hovered icon and nearby icons with progressive scaling.
- **Cursor Glow:** Casts an accent lighting aura over the active item.
- **Glow + Bubble Magnification:** Combines fluid magnification with accent glow.
- **Emphasize Hovered Icon:** Subtly dims inactive items to bring clear focus to the active icon.

---

## 🌐 Native Multilingual Support (12 Languages)

The complete interface, settings dialogs, menus, and system tips are natively translated into **12 languages**:

| Language | Code | Status |
| :--- | :---: | :---: |
| 🇧🇷 **Português (Brasil)** | `pt-BR` | ✅ Full Translation |
| 🇵🇹 **Português (Portugal)** | `pt-PT` | ✅ Full Translation |
| 🇺🇸 **English** | `en` | ✅ Full Translation |
| 🇪🇸 **Español** | `es` | ✅ Full Translation |
| 🇫🇷 **Français** | `fr` | ✅ Full Translation |
| 🇩🇪 **Deutsch** | `de` | ✅ Full Translation |
| 🇮🇹 **Italiano** | `it` | ✅ Full Translation |
| 🇯🇵 **日本語** | `ja` | ✅ Full Translation |
| 🇨🇳 **简体中文** | `zh-CN` | ✅ Full Translation |
| 🇷🇺 **Русский** | `ru` | ✅ Full Translation |
| 🇰🇷 **한국어** | `ko` | ✅ Full Translation |
| 🇮🇳 **हिन्दी** | `hi` | ✅ Full Translation |

The language matching Windows is selected automatically on first launch. Any manual selection in **General** is permanently remembered.

---

## 💾 Backup and Profile Restoration

- **Full ZIP Export:** Backs up all docks, items, preferences, styles, fonts, cached shortcuts, and custom icon assets (saved as PNG in `IconAssets/`).
- **Versioned Manifest (v3) with SHA Hashes:** Validates all data before applying; automatically rolls back if any file is corrupted.
- **Automated Scheduling:** Set daily or monthly automated backups with customizable retention limits (e.g. keep latest 10 copies).
- **Selective Restoration:** Restore either the active dock or all registered docks at once.

---

## ⚙️ Factory Default Settings

When creating a new dock or selecting **Restore original settings**, the clean default configuration includes:

- **General:** Start with Windows enabled, running indicators active, `+` and Settings buttons visible, clock with seconds enabled, Recycle Bin off, start hidden off.
- **Icons:** 34 px size, 100% opacity, high rendering quality, **Glow + bubble magnification** (2× scale, 500 ms transition).
- **Position:** Top edge centered (0% offset, -5 px compensation).
- **Style:** Sapphire theme, compact rectangle, 20% dock opacity, 1% soft border, hover captions in Arial Bold (~10 pt).
- **Backups:** Automatic daily backups at 12:00, saving all docks with 10 copies kept in `Backups/`.

### ✨ What's New in 1.1.0

- **Zero ghost-icon startup:** The window starts hidden (`Opacity="0"` with action buttons initially collapsed) until profile loading, icon rendering, layout, and exact positioning finish, eliminating the floating `⚙` and `＋` flash on the desktop.
- **Faster, more precise startup:** Profile migrations are batched into a single write, duplicate startup rendering passes were removed, secondary docks load after the primary dock's first frame, and identity reconciliation only writes when state actually changes.
- **In-memory icon and shortcut cache:** Extracted icons (`GetAppIcon`), images (`GetImage`), and `.lnk` target resolution (`ResolveShortcutTarget`) are cached in memory and invalidated by file last-write timestamp.
- **Lower idle overhead:** `RefreshRunningIndicators` is re-entrancy guarded and throttled to every 2 seconds; second-instance wakeups now use `ThreadPool.RegisterWaitForSingleObject` instead of 200 ms polling.

---

## 📦 How to Run (100% Portable)

1. Go to the official [Releases page](https://github.com/Emertels/NocturneDock/releases).
2. Download `NocturneDock-1.1.0-win-x64.zip`.
3. Extract the ZIP into any directory (e.g. `C:\Programs\NocturneDock` or on a USB Drive).
4. Launch `NocturneDock.exe`.
5. Enjoy! The app is fully self-contained and does not require a separate .NET runtime installation.

---

## 🛠️ Build and Development

To compile the source code from scratch:

1. Ensure the [.NET 9 SDK](https://dotnet.microsoft.com/) is installed on Windows.
2. Clone the repository:
   ```bash
   git clone https://github.com/Emertels/NocturneDock.git
   cd NocturneDock
   ```
3. Build in Release mode:
   ```powershell
   dotnet build NocturneDock.csproj -c Release
   ```
4. Publish a single-file self-contained portable build:
   ```powershell
   dotnet publish NocturneDock.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -o portable
   ```

Developer and AI agent documentation: [Português (Brasil)](AGENTS.md) · [English](AGENTS.en.md).

---

## 📄 License

Distributed under the **MIT** license. See the [LICENSE](LICENSE) file for more details.

---

## 👨‍💻 About the Author

Developed and maintained by **Emerson Teles** (known in the community as **Emertels**).

Technology enthusiast, computer hardware & systems enthusiast, gamer, and software localization/translator for Brazilian Portuguese (PT-BR). Developer focused on practical utilities, productivity software, intelligent PowerShell automations, and complete technical localization solutions bringing modern tools to the community.

### 🛠️ Projects & Contributions

- [AI-Chat-Vault](https://github.com/Emertels/AI-Chat-Vault) — Portable backup and local conversation recovery for 20+ AI platforms and assistants.
- [Antigravity — Tradução PT-BR](https://github.com/Emertels/Antigravity-Traducao-PTBR) — Complete Brazilian Portuguese localization for Google Antigravity Desktop.
- [Codex Router — Tradução PT-BR](https://github.com/Emertels/CodexRouter-Traducao-PTBR) — Translation and localization package for Codex Router Control Center in PT-BR.
- [Cursor AI — Tradução PT-BR](https://github.com/Emertels/Cursor-Traducao-PTBR) — Deep localization of Cursor AI for Brazilian Portuguese.
- [Devin AI — Tradução PT-BR](https://github.com/Emertels/Devin-Traducao-PTBR) — Complete Brazilian Portuguese localization for Devin Desktop.
- [GPU Tweak III — Tradução PT-BR](https://github.com/Emertels/GPU-Tweak-III-Traducao-PTBR) — Brazilian Portuguese translation and automated installer for ASUS GPU Tweak III.
- [ICSee Desktop Viewer](https://github.com/Emertels/ICSee-Desktop-Viewer) — Modern and portable desktop app to view and control ICSee and ONVIF cameras on Windows.
- [Microsoft Photos Fix](https://github.com/Emertels/Microsoft-Photos-Fix) — Complete PowerShell and C# fix for instant launch and photo viewing in Windows Photos app.
- [Nocturne Dock](https://github.com/Emertels/NocturneDock) — Portable, minimalist dark-themed dock for Windows with multi-dock support.
- [PSBBN-Translator](https://github.com/Emertels/PSBBN-Translator) — Enterprise localization suite for the PSBBN Definitive Project (PlayStation 2) across 40 languages.
- [Silent Hill 4: The Room — Tradução PT-BR](https://github.com/Emertels/Silent-Hill-4-The-Room-Traducao-PTBR) — Complete Brazilian Portuguese translation and patch for PC.
- [Silent Hill: Homecoming — Tradução PT-BR](https://github.com/Emertels/Silent-Hill-Homecoming-Traducao-PTBR) — Complete translation and review for PC in Brazilian Portuguese.
- [Suite-Emuladores](https://github.com/Emertels/Suite-Emuladores) — Intelligent PowerShell suite for automated updates and downloads of 56 emulators and frontends.
- [Xbox 360 Controller Calibration Tool](https://github.com/Emertels/Xbox-360-Controller-Calibration-Tool) — Professional calibration utility for Xbox 360 controllers on Windows.
- [ZCode — Tradução PT-BR](https://github.com/Emertels/ZCode-Traducao-PTBR) — Complete Brazilian Portuguese localization for ZCode Desktop.

### 🌐 Connect with me & Official Communities

<div align="left">

[![GitHub](https://img.shields.io/badge/GitHub-Emertels-181717?style=for-the-badge&logo=github&logoColor=white)](https://github.com/emertels)
[![Website](https://img.shields.io/badge/Website-Emerson_Teles-0070F3?style=for-the-badge&logo=googlechrome&logoColor=white)](https://emertels.github.io)
[![Discord](https://img.shields.io/badge/Discord-Emertels%20Server-5865F2?style=for-the-badge&logo=discord&logoColor=white)](https://emertels.github.io/discord)
[![X / Twitter](https://img.shields.io/badge/X_Twitter-@emertels-000000?style=for-the-badge&logo=x&logoColor=white)](https://x.com/emertels)
[![YouTube](https://img.shields.io/badge/YouTube-Emerson_Teles-FF0000?style=for-the-badge&logo=youtube&logoColor=white)](https://www.youtube.com/@emersonteles2379)
[![Telegram](https://img.shields.io/badge/Telegram-Aplicativos%20Mods-2CA5E0?style=for-the-badge&logo=telegram&logoColor=white)](https://t.me/apksmodsandroid)
[![Ko-fi](https://img.shields.io/badge/Ko--fi-Apoiar%20Projeto-FF5E5B?style=for-the-badge&logo=kofi&logoColor=white)](https://ko-fi.com/emertels)

</div>
