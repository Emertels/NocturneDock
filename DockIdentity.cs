using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace NocturneDock;

public partial class MainWindow
{
    // File names remain stable when the primary role moves. This prevents a
    // promotion from replacing another profile or breaking backup references.
    private bool explicitDockExitRequested;
    private TextBlock? settingsTitleText;

    private static string ResolveStartupPrimaryProfile()
    {
        const string originalProfile = "NocturneDock.json";
        try
        {
            var manifest = Path.Combine(AppContext.BaseDirectory, "NocturneDocks.json");
            var registered = File.Exists(manifest)
                ? JsonSerializer.Deserialize<List<string>>(File.ReadAllText(manifest)) ?? new()
                : new List<string>();
            var names = registered.Concat(new[] { originalProfile })
                .Where(IsDockProfileBackupFile).Distinct(StringComparer.OrdinalIgnoreCase);
            var profiles = new List<(string File, DockSettings Settings)>();
            foreach (var name in names)
            {
                if (!string.Equals(name, Path.GetFileName(name), StringComparison.Ordinal)) continue;
                try
                {
                    var path = Path.Combine(AppContext.BaseDirectory, name);
                    if (File.Exists(path) && JsonSerializer.Deserialize<DockSettings>(File.ReadAllText(path)) is { } profile)
                        profiles.Add((name, profile));
                }
                catch { /* One unreadable secondary profile must not block startup. */ }
            }
            return profiles.FirstOrDefault(item => item.Settings.IsPrimaryDock == true).File
                ?? profiles.FirstOrDefault(item => item.File.Equals(originalProfile, StringComparison.OrdinalIgnoreCase)
                    && item.Settings.IsPrimaryDock is null).File
                ?? profiles.FirstOrDefault().File
                ?? originalProfile;
        }
        catch { return originalProfile; }
    }

    private string GetDockIdentityName(bool localized)
    {
        string Text(string value) => localized ? Translate(value) : value;
        var edge = IsDockEdge(settings.Edge) ? settings.Edge : "Livre";
        if (isPrimary) return $"{Text("Dock principal")} · {Text(edge)}";
        return edge switch
        {
            "Superior" => Text("Dock superior"),
            "Inferior" => Text("Dock inferior"),
            "Esquerda" => Text("Dock à esquerda"),
            "Direita" => Text("Dock à direita"),
            _ => $"Nocturne Dock · {Text("Livre")}"
        };
    }

    private string DockDisplayName => GetDockIdentityName(true);

    private void RefreshDockIdentity()
    {
        settings.IsPrimaryDock = isPrimary;
        settings.ProfileName = GetDockIdentityName(false);
        Title = DockDisplayName;
        if (settingsWindow is not { } dialog) return;
        dialog.Title = $"{Translate("Configurações do")} {DockDisplayName}";
        if (settingsTitleText is not null) settingsTitleText.Text = dialog.Title;
        foreach (var heading in FindVisualChildren<TextBlock>(dialog).Where(text => Equals(text.Tag, "NOCTURNE_PROFILE_VERSION")))
            heading.Text = $"{DockDisplayName.ToUpperInvariant()}  ·  1.1.0";
    }

    private static void ReconcileDockIdentities(MainWindow? retired = null)
    {
        if (explicitApplicationExitRequested || backupRestoreInProgress) return;
        var docks = Application.Current.Windows.OfType<MainWindow>()
            .Where(dock => !ReferenceEquals(dock, retired) && dock.IsLoaded).ToList();
        if (docks.Count == 0) return;
        var primary = docks.FirstOrDefault(dock => dock.isPrimary) ?? docks[0];
        Application.Current.MainWindow = primary;
        foreach (var dock in docks)
        {
            var shouldBePrimary = ReferenceEquals(dock, primary);
            var roleChanged = dock.isPrimary != shouldBePrimary;
            var expectedName = dock.GetDockIdentityName(false);
            var identityChanged = roleChanged || dock.settings.IsPrimaryDock != shouldBePrimary || dock.settings.ProfileName != expectedName;
            dock.isPrimary = shouldBePrimary;
            dock.RefreshDockIdentity();
            var profileFileName = Path.GetFileName(dock.settingsFile);
            dock.SaveDockManifest(profileFileName);
            if (identityChanged) dock.SaveSettings();
            if (!roleChanged) continue;
            dock.SetupTrayIcon();
            if (shouldBePrimary)
            {
                dock.ApplyStartupSetting();
                dock.backupScheduleTimer.Start();
            }
            else dock.backupScheduleTimer.Stop();
            dock.RefreshSettingsForPrimaryRole();
        }
    }

    private void RefreshSettingsForPrimaryRole()
    {
        if (settingsWindow is not { IsLoaded: true } dialog) return;
        // Primary-only settings need their event handlers rebuilt once on
        // promotion; preserve the user's current tab and window placement.
        var bounds = dialog.WindowState == WindowState.Normal
            ? new Rect(dialog.Left, dialog.Top, dialog.Width, dialog.Height) : dialog.RestoreBounds;
        var state = dialog.WindowState;
        var tabIndex = FindVisualChildren<TabControl>(dialog).FirstOrDefault()?.SelectedIndex ?? 0;
        Dispatcher.BeginInvoke(new Action(() =>
        {
            if (!ReferenceEquals(settingsWindow, dialog)) return;
            dialog.Close();
            OpenSettings();
            if (settingsWindow is not { } refreshed) return;
            if (!bounds.IsEmpty)
            {
                refreshed.Left = bounds.Left; refreshed.Top = bounds.Top;
                refreshed.Width = bounds.Width; refreshed.Height = bounds.Height;
            }
            if (FindVisualChildren<TabControl>(refreshed).FirstOrDefault() is { } tabs)
                tabs.SelectedIndex = Math.Clamp(tabIndex, 0, tabs.Items.Count - 1);
            refreshed.WindowState = state;
        }), DispatcherPriority.Background);
    }

    private void HandleDockIdentityClosed()
    {
        trayIcon?.Dispose();
        trayIcon = null;
        ReconcileDockIdentities(this);
    }
}
