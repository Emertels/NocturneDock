using System;
using System.IO;
using System.Text.Json;

namespace NocturneDock;

internal static class DockDefaults
{
    internal const string FileName = "DefaultDockSettings.json";
    private const string EmbeddedResourceName = "NocturneDock.DefaultDockSettings.json";

    public static DockSettings Create(string profileName, string edge, bool isPrimary)
    {
        var settings = Load();
        settings.ProfileName = profileName;
        settings.IsPrimaryDock = isPrimary;
        settings.SaveConfiguration = true;
        settings.Edge = edge;
        settings.FreeDockEdge = edge;
        settings.Left = -1;
        settings.Top = -1;
        settings.MonitorDeviceName = "";
        settings.LastAutomaticBackupPeriod = "";
        return settings;
    }

    public static DockSettings Load()
    {
        var path = Path.Combine(AppContext.BaseDirectory, FileName);
        if (File.Exists(path))
        {
            try
            {
                var settings = JsonSerializer.Deserialize<DockSettings>(File.ReadAllText(path));
                if (IsValid(settings)) return settings!;
            }
            catch { }
        }

        using var resource = typeof(DockDefaults).Assembly.GetManifestResourceStream(EmbeddedResourceName)
            ?? throw new InvalidDataException("O padrão interno do Nocturne Dock não está disponível.");
        using var reader = new StreamReader(resource);
        var embedded = JsonSerializer.Deserialize<DockSettings>(reader.ReadToEnd())
            ?? throw new InvalidDataException("O padrão interno do Nocturne Dock está inválido.");
        if (!IsValid(embedded)) throw new InvalidDataException("O padrão interno do Nocturne Dock contém itens inválidos.");
        return embedded;
    }

    public static bool IsValid(DockSettings? settings)
    {
        if (settings?.Entries is null || settings.Entries.Count != 1) return false;
        foreach (var entry in settings.Entries)
        {
            if (entry is null || entry.IsSeparator
                || entry.DockletType != "Relógio"
                || !string.IsNullOrWhiteSpace(entry.Path)
                || !string.IsNullOrWhiteSpace(entry.ShortcutBackupPath)
                || !string.IsNullOrWhiteSpace(entry.IconPath)) return false;
        }
        return true;
    }
}
