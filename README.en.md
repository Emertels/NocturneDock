# Nocturne Dock 1.0.0

[Português (Brasil)](README.md) · English · [Changelog in 12 languages](Changelog.html)

A portable Windows dock with a dark interface, pinned shortcuts, and multiple independent docks.

<p align="center">
  <img src="assets/screenshots/settings-general.png" alt="Nocturne Dock settings" width="32%" />
  <img src="assets/screenshots/settings-about.png" alt="About Nocturne Dock" width="32%" />
  <img src="assets/screenshots/dock-context-menu.png" alt="Dock context menu" width="32%" />
</p>

**Version 1.0.0 · Windows 10/11 · x64** · [Download for Windows](https://github.com/Emertels/NocturneDock/releases/download/v1.0.0/NocturneDock-1.0.0-win-x64.zip) · [Source code](https://github.com/Emertels/NocturneDock)

## Portable application

Download the portable package from the [version 1.0.0 page](https://github.com/Emertels/NocturneDock/releases/tag/v1.0.0), extract the ZIP, and open `NocturneDock.exe`. The app is self-contained for Windows x64 and does not require a separate .NET installation. Keep the executable and its distributed companion files together. Settings are stored beside the app; automatic backups are saved in `Backups/`.

## Using the dock

The overall **Caption opacity** control comes first and applies to the complete caption. It is followed by separate shadow, underline, background, and background outline opacity controls. The last control is labeled **Label background outline opacity**.

Dock names follow their position automatically. The main dock is shown as **Main dock · Top/Bottom/Left/Right**; other docks use their edge name. Removing or exiting the main dock while other docks remain open promotes another dock; a sole remaining copy becomes the main dock. Promotion preserves items, preferences, and the profile file, updates open settings, and survives restart and backup restoration. Duplication copies appearance and items while keeping exactly one main dock.

- Use **+** or the context menu to select multiple files or applications at once, and to add folders, blank icons, and separators. Items selected with **+** are inserted in selection order. Desktop files and folders can also be chosen in the picker or dragged directly onto the dock. Clock and Recycle Bin are unique system items controlled in **General → Dock and shortcuts**.
- Drop files and folders from Explorer at the desired location. An insertion marker shows where the shortcut will be placed. The same file can be pinned more than once.
- Drag icons and separators to reorder them. The preview preserves the complete icon or separator at its original size. Neighbors slide aside while hover effects are paused. Separators can be inserted between icons in either orientation. Release an item outside the visible dock surface to remove it; the boundary follows the dock's current size and orientation, and removal uses a smoke effect.
- Hold **Ctrl** and drag an icon to the desktop to create a shortcut. The original item and the dock order stay unchanged. Successful creation displays small squares in the theme color. Separators dragged outside are removed even with Ctrl. Disabling animations disables both effects.
- Hold **Ctrl + Shift** before clicking to move an entire dock, including secondary docks. The translucent snap preview appears when the dock surface itself is within 14 pixels of the usable desktop edge, then stays stable until it moves 24 pixels away. Cursor proximity alone does not trigger it. The preview uses the dock's actual size and destination orientation. Open captions follow the movement. Position controls update while an edge is targeted; releasing applies the preview values. Losing capture cancels the gesture and restores the initial location. Dropping away from edges leaves the dock floating.
- Hold **Ctrl** and use the mouse wheel over the dock to resize icons and the modular bar together. The settings size slider and active snap preview follow the change. Scrolling without Ctrl does not resize the dock.
- Right-click an icon to edit its target, change its image, or remove it. Separators offer ten styles. Opening a context menu pauses magnification.
- With **Disable dock animations** enabled, separators also stay still under the pointer, including in bubble mode.
- If settings are minimized, select **Dock settings…** from the context menu to restore and activate the existing window.
- Running application indicators are centered above each icon: a rounded green square means a window is open, a yellow dash means its window is minimized, and a blue dot means the process is running in the background without a visible window.
- **Show clock in Dock** and **Show Recycle Bin in Dock** each control one system item. Settings, **+**, clock, and Recycle Bin can also be removed by dragging them outside; the matching settings checkboxes follow the removal. Toggling these items preserves the selected edge, monitor, offset, and edge distance.
- **Create another dock** uses the defaults without personal items. **Duplicate dock** copies the source dock's settings and items to an independent profile at the chosen edge.
- Settings apply immediately. Choose among Pill, Soft rectangle, and Compact rectangle shapes, and seven themes: Sapphire, Forest, Amethyst, Amber, Ruby, Rose Quartz, and Citrine. Older Midnight profiles use Sapphire and retain the blue accent. Dock and icon opacity are independent.
- Bar thickness uses a **0.0–10.0** scale in **0.1** steps, mapped to **0–5 px** without resizing icons. Border visibility uses **1–100%**. Position includes monitor, edge, percentage offset, and perpendicular edge distance. The pixel distance works consistently on all four edges. Offset and distance updates move existing captions with the dock without requiring mouse hover.
- Under **Style → Labels**, customize font family, style, size, text color, background outline color and opacity, underline opacity, and shadow color and opacity. Font levels **1–10** map to **8–12 pt**. The four opacity sliders control background fill, outline, underline, and shadow independently, and remain editable while their effects are off.
- Background fill and its outline are independent: an outline can be shown around transparent content. Background, outline, underline, and shadow updates apply directly to the preview and existing captions without rebuilding dock items.
- Changing the theme resets caption text, outline, and shadow to the new accent. Subsequent manual edits remain until another theme change. Font and color pickers are dark, rounded, nonmodal, and theme-aware, including their hover states and scrollbars. Changes apply live; the color window's X closes it without a confirmation button. The main settings window remains usable.
- Fixed labels and hover labels are alternative modes; enabling either disables the other. Both use the same font and visual settings. Captions sit outside the bar and do not increase its dimensions. Words stay whole and content is not truncated. Captions follow icon magnification, reordering, whole-dock movement, and auto-hide, and share the dock's window stacking order.
- Hover captions appear immediately and wrap at words: below a top dock, above a bottom dock, right of a left dock, and left of a right dock. Vertical docks use each item's own height; caption text does not widen the bar. Settings stay first and **+** stays last without large empty gaps. Items are not hidden or scrolled with the mouse wheel.
- In **General**, choose Brazilian Portuguese, European Portuguese, English, Spanish, French, German, Italian, Japanese, Simplified Chinese, Russian, Korean, or Hindi. First launch and default restoration detect the Windows language; normal startup preserves the saved preference. Settings text updates when the language changes.
- At the end of **About** tips, buttons open the author's **GitHub**, **YouTube**, **Discord**, and **Ko-fi**, in that order, in the default browser. Each has a vector icon and a localized short tooltip.
- The tray menu can show or hide docks. **General** controls the tray icon, startup with Windows, and starting hidden. Starting the desktop shortcut again restores hidden docks even if the tray icon is not visible.
- The settings title-bar X either exits the application or closes settings while keeping the docks running, according to **Close behavior**. Auto-hidden docks move fully outside the work area and do not cover the taskbar. Auto-hide only operates when the dock touches an edge; floating docks remain visible.

## Shortcut properties and launch modes

Open **Icon properties** to edit the name, target, **Start in** folder, and launch mode. Program shortcuts display the resolved program target while preserving the original shortcut if the target is unchanged. Choose **Normal**, **Minimized**, or **Maximized**. Windows applies the requested state, and the dock follows the application's window when necessary. Some applications may briefly appear before minimizing or control their own window state.

Click the preview once to open the dark Windows icon picker, use **Browse this computer…** to select a file, or drop an icon/image file onto the preview. The back arrow returns to properties inside the same window. The preview tooltip has two lines and adapts its width to the language. Dialogs open centered and can be dragged by their header.

With multiple docks open, **Exit this dock** closes only the selected dock; **Exit all docks** exits the application. Both bar and icon menus support exiting all docks, including duplicated docks. Closing a secondary dock preserves its profile; **Cancel this dock** removes its registration after confirmation.

## Hover effects

The six effects appear in this order:

- **None:** normal appearance, without magnification or glow.
- **Flat magnification:** enlarges only the focused icon, without glow.
- **Bubble magnification:** gradually enlarges nearby icons according to pointer distance and moves nearby separators when animations are enabled.
- **Glow:** a soft halo on the focused icon, without magnification.
- **Glow + flat magnification:** localized glow and focused-icon enlargement.
- **Glow + bubble magnification:** localized glow and gradual enlargement.

**Highlight icon under cursor** makes other icons slightly translucent in active modes. Resting opacity stays stable while crossing gaps. **Translucent aura on hover** is independent and also works in None mode. Intensity, scale, smoothness, and speed control magnification and transitions.

## Backup and restoration

In Backups, the time field is 60 px wide with rounded corners and theme-colored selection/focus. All four backup and restore buttons use a translucent theme-colored hover highlight, including after changing themes with settings open.

A complete backup includes all saved profiles and open docks, with every preference, entry, launch mode, name, position, monitor, clock, Recycle Bin, style, font, color, opacity, animation, and schedule. Cached shortcuts and custom icons are embedded in the ZIP with portable references. Version 3 ZIPs also include `DefaultDockSettings.json`, used by **Restore original settings** and new docks. The manifest records the main profile, profiles, defaults file, and hashes for all payloads; restoration validates references before writing, adjusts paths to the current folder, and rolls changes back on a write failure. Version 1 and 2 backups and older ZIPs without a manifest remain supported. **Current dock** includes the selected profile, dependencies, and app-wide defaults; **All docks** also includes other registered profiles and the dock registry.

In **Backups**, export the current dock or all docks to ZIP. The save dialog starts in the `Backups` folder beside the application. Backups use live settings for open docks and saved profiles for others. They include every persisted setting and entry field: tab preferences, ordering, separators, unique system items, launch modes, and working folders. Cached shortcuts are stored in `Shortcuts/`; available custom icons are embedded as PNG files in `IconAssets/`, including icons extracted from Windows libraries. Linked programs and documents must remain available on the computer. The application executable is not included.

New ZIPs include a versioned manifest with hashes. Restoration validates and stages all profiles, shortcuts, and icon assets before applying them. Assets are installed before profiles, internal paths are converted to local paths, and failed writes roll back earlier files. Restoring a secondary profile registers it without replacing other docks. Old archives without a manifest remain supported and restore the fields and assets they contain. In-memory settings do not overwrite restored files during shutdown.

Configure daily or monthly automatic backups, time, scope, and retention. Manual exports can include the current dock or all docks. The save dialog starts in the `Backups` folder beside the application. **Restore original settings** uses the defaults below and removes the selected dock's personal shortcuts and separators after confirmation.

## Default settings

The current defaults were captured from the saved primary profile on **2026-10-27** and are stored in `DefaultDockSettings.json`. New docks and **Restore original settings** use the same complete preference set without copying personal shortcuts, separators, monitor identifiers, or coordinates. Existing profiles remain unchanged; Duplicate Dock continues to copy its source profile.

- **General:** start with Windows, running indicators, Settings, **+**, clock with seconds, and tooltips on; tray icon, start hidden, and Recycle Bin off. Language follows Windows. The default profile has no personal shortcuts or separators.
- **Icons:** 34 px, 100% opacity, 0 px spacing, **High (slow)** quality, cursor emphasis on, aura off. **Glow + bubble magnification**, 2× scale, 500 ms transition, 100% speed; intensity follows the saved template.
- **Position:** top edge, 0% offset, saved compensation -5 px. Each new Dock uses the requested edge and does not reuse the source Dock's monitor or coordinates.
- **Style:** Sapphire, compact rectangle, 20% Dock opacity, soft border at 1% visibility, thickness 0.0. Hover captions on and fixed captions off; Arial Bold at approximately 10.02 pt. Background, shadow, and underline start off; background outline is on. All four effect opacities start at 20%. Colors follow the theme until manually changed.
- **Behavior:** auto-hide off; 700 ms hide and 150 ms show transitions. Layer **Always below**; other behavior uses the complete values stored in the defaults file.
- **Backups:** automatic, daily at 12:00, all docks, with 10 copies retained.

**Caption opacity** ranges from 0% to 100% and controls the complete caption (text, background, outline, underline, and shadow), including custom colors and fonts. It appears first in the opacity controls and starts at 100%. The next four controls adjust each effect independently. Version 3 backups save this preference with the full profile and global defaults; older backups without the field restore it at 100%. Opacity changes are applied directly to captions already on screen without rebuilding them.

Version 3 backups also include `DefaultDockSettings.json`, so restoring an archive restores the defaults used by **Restore original settings** and newly created docks. A **Current dock** archive contains that global defaults file plus the selected dock and its dependencies; **All docks** also contains the other registered profiles and dock registry. Version 1 and 2 archives, and older ZIPs without a manifest, remain supported.

The **Style** tab follows **General**. Caption color controls distinguish shadow from outline; the interface label is **Outline color**, and each picker has its own translated window title.

## Project

WPF application in C#/.NET 9, version 1.0.0, published as a self-contained single-file Windows x64 executable. `NocturneDock.ico` is embedded and also included for the notification area. Developer instructions are in [AGENTS.en.md](AGENTS.en.md) and [AGENTS.md](AGENTS.md).

Build with `dotnet build NocturneDock.csproj -c Release`. Publish with `dotnet publish NocturneDock.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -o portable`.

## Author and community

[GitHub](https://github.com/Emertels?tab=repositories) · [YouTube](https://www.youtube.com/@emersonteles2379) · [Discord](https://emertels.github.io/discord) · [Ko-fi](https://ko-fi.com/emertels)
