using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace NocturneDock;

public partial class MainWindow
{
    private static bool TryGetBackupShortcutPath(string path, out string relativePath)
    {
        relativePath = "";
        if (string.IsNullOrWhiteSpace(path)) return false;
        var normalized = path.Replace('\\', '/');
        var marker = normalized.IndexOf("/Shortcuts/", StringComparison.OrdinalIgnoreCase);
        if (marker >= 0) normalized = normalized[(marker + 1)..];
        if (!normalized.StartsWith("Shortcuts/", StringComparison.OrdinalIgnoreCase)
            || !IsSafeBackupRelativePath(normalized)
            || !(normalized.EndsWith(".lnk", StringComparison.OrdinalIgnoreCase)
                || normalized.EndsWith(".url", StringComparison.OrdinalIgnoreCase))) return false;
        relativePath = normalized;
        return true;
    }

    private static void AddBackupShortcut(ZipArchive archive, DockEntry entry)
    {
        var cached = ResolveShortcutBackup(entry.ShortcutBackupPath);
        var source = cached is not null && File.Exists(cached) ? cached : null;
        var targetPath = string.IsNullOrWhiteSpace(entry.Path) ? "" : entry.Path;
        var extension = Path.GetExtension(targetPath);
        if (source is null && (extension.Equals(".lnk", StringComparison.OrdinalIgnoreCase)
            || extension.Equals(".url", StringComparison.OrdinalIgnoreCase)))
        {
            var original = Path.IsPathRooted(targetPath) ? targetPath : Path.Combine(AppContext.BaseDirectory, targetPath);
            if (File.Exists(original)) source = original;
        }
        if (source is null)
        {
            if (!string.IsNullOrWhiteSpace(entry.ShortcutBackupPath))
                throw new InvalidDataException("Não foi possível incluir o atalho no backup.\n" + entry.Name);
            return;
        }

        if (!new[] { ".lnk", ".url" }.Contains(Path.GetExtension(source), StringComparer.OrdinalIgnoreCase))
            throw new InvalidDataException("Não foi possível incluir o atalho no backup.\n" + entry.Name);
        var bytes = File.ReadAllBytes(source);
        // A deterministic GUID-sized name deduplicates shortcut payloads and
        // stays compatible with the existing cache cleanup policy.
        var asset = "Shortcuts/" + Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes))[..32].ToLowerInvariant()
            + Path.GetExtension(source).ToLowerInvariant();
        var existing = archive.Entries.FirstOrDefault(item => item.FullName.Equals(asset, StringComparison.OrdinalIgnoreCase));
        if (existing is not null && !GetBackupEntryHash(existing).Equals(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes)), StringComparison.OrdinalIgnoreCase))
        {
            asset = "Shortcuts/" + Guid.NewGuid().ToString("N") + Path.GetExtension(source).ToLowerInvariant();
            existing = null;
        }
        if (existing is null)
        {
            using var output = archive.CreateEntry(asset, CompressionLevel.Optimal).Open();
            output.Write(bytes);
        }
        else asset = existing.FullName;
        entry.ShortcutBackupPath = asset;
        var cacheRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "Shortcuts")) + Path.DirectorySeparatorChar;
        if (TryGetBackupShortcutPath(targetPath, out _)
            && (!Path.IsPathRooted(targetPath) || Path.GetFullPath(targetPath).StartsWith(cacheRoot, StringComparison.OrdinalIgnoreCase)))
            entry.Path = asset;
    }

    private static void RewriteBackupShortcutPaths(JsonObject profile, string? validationRoot)
    {
        if (profile["Entries"] is not JsonArray entries) return;
        foreach (var entry in entries.OfType<JsonObject>())
        {
            var cachedPath = entry["ShortcutBackupPath"]?.GetValue<string>() ?? "";
            TryGetBackupShortcutPath(cachedPath, out var cachedRelative);
            foreach (var field in new[] { "ShortcutBackupPath", "Path" })
            {
                if (entry[field] is not JsonValue value || !value.TryGetValue<string>(out var path)
                    || !TryGetBackupShortcutPath(path, out var relative)) continue;
                if (field == "Path" && !relative.Equals(cachedRelative, StringComparison.OrdinalIgnoreCase)) continue;
                var local = relative.Replace('/', Path.DirectorySeparatorChar);
                if (!File.Exists(Path.Combine(validationRoot ?? AppContext.BaseDirectory, local))) continue;
                entry[field] = field == "ShortcutBackupPath" ? relative : Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, local));
            }
        }
    }

    private void AddBackupDockRegistry(ZipArchive archive, IReadOnlyCollection<string> includedProfiles, IEnumerable<string> liveProfiles, string primaryProfile)
    {
        var registered = File.Exists(manifestFile)
            ? JsonSerializer.Deserialize<List<string>>(File.ReadAllText(manifestFile)) ?? new()
            : new List<string>();
        registered = registered.Concat(liveProfiles)
            .Where(name => includedProfiles.Contains(name, StringComparer.OrdinalIgnoreCase))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(name => !name.Equals(primaryProfile, StringComparison.OrdinalIgnoreCase)).ToList();
        using var writer = new StreamWriter(archive.CreateEntry("NocturneDocks.json", CompressionLevel.Optimal).Open(), new UTF8Encoding(false));
        writer.Write(JsonSerializer.Serialize(registered, new JsonSerializerOptions { WriteIndented = true }));
    }

    private void RestoreBackupArchive(string sourceArchivePath)
    {
        var stagingRoot = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "NocturneDock-Restore-" + Guid.NewGuid().ToString("N"));
        try
        {
            Directory.CreateDirectory(stagingRoot);
            using var archive = ZipFile.OpenRead(sourceArchivePath);
            var entries = archive.Entries.Where(entry => entry.Name.Length > 0).ToList();
            var normalizedNames = entries.Select(entry => entry.FullName.Replace('\\', '/')).ToList();
            if (normalizedNames.Distinct(StringComparer.OrdinalIgnoreCase).Count() != normalizedNames.Count)
                throw new InvalidDataException("O backup contém caminhos duplicados.");

            var metadataEntries = entries.Where(entry => string.Equals(entry.FullName.Replace('\\', '/'), "BackupManifest.json", StringComparison.OrdinalIgnoreCase)).ToList();
            if (metadataEntries.Count > 1) throw new InvalidDataException("O backup contém mais de um manifesto.");
            BackupArchiveManifest? backupManifest = null;
            if (metadataEntries.Count == 1)
            {
                using var reader = new StreamReader(metadataEntries[0].Open());
                backupManifest = JsonSerializer.Deserialize<BackupArchiveManifest>(reader.ReadToEnd())
                    ?? throw new InvalidDataException("O manifesto do backup está inválido.");
                if (backupManifest.FormatVersion is not (1 or 2 or 3) || !string.Equals(backupManifest.Product, "Nocturne Dock", StringComparison.Ordinal))
                    throw new InvalidDataException("A versão do backup não é compatível.");
                backupManifest.Sha256 ??= new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                backupManifest.ProfileFiles ??= new List<string>();
                if (backupManifest.Scope is not ("AllDocks" or "CurrentDock")
                    || backupManifest.ProfileFiles.Any(name => !string.Equals(name, System.IO.Path.GetFileName(name), StringComparison.Ordinal)
                        || !IsDockProfileBackupFile(name)))
                    throw new InvalidDataException("O manifesto do backup contém dados inválidos.");

                var archivedEntries = entries.Where(entry => !ReferenceEquals(entry, metadataEntries[0])).ToList();
                var hashes = backupManifest.Sha256.ToDictionary(pair => pair.Key.Replace('\\', '/'), pair => pair.Value, StringComparer.OrdinalIgnoreCase);
                if (hashes.Count != archivedEntries.Count)
                    throw new InvalidDataException("O backup está incompleto ou foi alterado.");
                foreach (var entry in archivedEntries)
                {
                    var name = entry.FullName.Replace('\\', '/');
                    if (!hashes.TryGetValue(name, out var expectedHash)
                        || !string.Equals(GetBackupEntryHash(entry), expectedHash, StringComparison.OrdinalIgnoreCase))
                        throw new InvalidDataException("O backup está incompleto ou foi alterado.");
                }
            }

            var profileEntries = new List<ZipArchiveEntry>();
            var iconEntries = new List<(ZipArchiveEntry Entry, string RelativePath)>();
            var shortcutEntries = new List<(ZipArchiveEntry Entry, string RelativePath)>();
            ZipArchiveEntry? dockManifestEntry = null;
            ZipArchiveEntry? defaultSettingsEntry = null;
            var assetsInArchive = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var entry in entries)
            {
                var archivePath = entry.FullName.Replace('\\', '/');
                if (TryGetBackupIconAssetPath(archivePath, out var iconRelativePath))
                {
                    var expectedNameHash = System.IO.Path.GetFileNameWithoutExtension(iconRelativePath);
                    if (!string.Equals(GetBackupEntryHash(entry), expectedNameHash, StringComparison.OrdinalIgnoreCase))
                        throw new InvalidDataException("Um ícone do backup está corrompido.");
                    assetsInArchive.Add(archivePath);
                    iconEntries.Add((entry, iconRelativePath.Replace('\\', '/')));
                    continue;
                }

                if (!IsSafeBackupRelativePath(archivePath)) continue;
                if (!archivePath.Contains('/') && string.Equals(archivePath, DockDefaults.FileName, StringComparison.OrdinalIgnoreCase))
                {
                    defaultSettingsEntry = entry;
                    continue;
                }
                if (!archivePath.Contains('/') && string.Equals(archivePath, "NocturneDocks.json", StringComparison.OrdinalIgnoreCase))
                {
                    dockManifestEntry = entry;
                    continue;
                }
                if (!archivePath.Contains('/') && IsDockProfileBackupFile(archivePath))
                {
                    profileEntries.Add(entry);
                    continue;
                }
                if (archivePath.StartsWith("Shortcuts/", StringComparison.OrdinalIgnoreCase)
                    && (archivePath.EndsWith(".lnk", StringComparison.OrdinalIgnoreCase) || archivePath.EndsWith(".url", StringComparison.OrdinalIgnoreCase)))
                    shortcutEntries.Add((entry, archivePath));
            }

            var profileNames = profileEntries.Select(entry => System.IO.Path.GetFileName(entry.FullName)).ToHashSet(StringComparer.OrdinalIgnoreCase);
            if (profileEntries.Count == 0)
            {
                throw new InvalidDataException("O arquivo selecionado não contém configurações do Nocturne Dock.");
            }
            if (backupManifest is not null && !backupManifest.ProfileFiles.ToHashSet(StringComparer.OrdinalIgnoreCase).SetEquals(profileNames))
                throw new InvalidDataException("O manifesto do backup não corresponde aos perfis incluídos.");

            if (backupManifest is { FormatVersion: >= 3 })
            {
                if (!string.Equals(backupManifest.DefaultSettingsFile, DockDefaults.FileName, StringComparison.Ordinal)
                    || defaultSettingsEntry is null)
                    throw new InvalidDataException("O backup não contém o padrão completo de configurações.");

                using var defaultsReader = new StreamReader(defaultSettingsEntry.Open());
                var defaultSettings = JsonSerializer.Deserialize<DockSettings>(defaultsReader.ReadToEnd());
                if (!DockDefaults.IsValid(defaultSettings))
                    throw new InvalidDataException("O padrão de configurações do backup é inválido.");
            }

            if (backupManifest is { FormatVersion: >= 2 }
                && !string.IsNullOrEmpty(backupManifest.PrimaryProfileFile)
                && !profileNames.Contains(backupManifest.PrimaryProfileFile))
                throw new InvalidDataException("O manifesto do backup não corresponde aos perfis incluídos.");

            if (dockManifestEntry is not null)
            {
                using var reader = new StreamReader(dockManifestEntry.Open());
                var registeredProfiles = JsonSerializer.Deserialize<List<string>>(reader.ReadToEnd())
                    ?? throw new InvalidDataException("O manifesto de Docks está inválido.");
                if (registeredProfiles.Any(name => !string.Equals(name, System.IO.Path.GetFileName(name), StringComparison.Ordinal)
                    || !IsDockProfileBackupFile(name)
                    || backupManifest is { FormatVersion: >= 2 } && !profileNames.Contains(name)))
                    throw new InvalidDataException("O manifesto contém o nome de um perfil inválido.");
            }

            var stagedFiles = new List<(string RelativePath, string StagedPath, int Order)>();
            foreach (var (entry, relativePath) in iconEntries)
                stagedFiles.Add(StageBackupEntry(entry, relativePath, 0, stagingRoot));
            foreach (var (entry, relativePath) in shortcutEntries)
                stagedFiles.Add(StageBackupEntry(entry, relativePath, 1, stagingRoot));

            if (defaultSettingsEntry is not null)
                stagedFiles.Add(StageBackupEntry(defaultSettingsEntry, DockDefaults.FileName, 2, stagingRoot));

            var shortcutNames = shortcutEntries.Select(item => item.RelativePath).ToHashSet(StringComparer.OrdinalIgnoreCase);
            foreach (var entry in profileEntries)
            {
                using var reader = new StreamReader(entry.Open());
                var json = reader.ReadToEnd();
                var profile = JsonSerializer.Deserialize<DockSettings>(json)
                    ?? throw new InvalidDataException("Não foi possível ler o perfil para o backup.\n" + entry.FullName);
                if (profile.Entries is null)
                    throw new InvalidDataException("O perfil não contém a lista de itens esperada.\n" + entry.FullName);
                if (backupManifest is { FormatVersion: >= 2 }
                    && string.Equals(backupManifest.PrimaryProfileFile, entry.FullName, StringComparison.OrdinalIgnoreCase)
                    && profile.IsPrimaryDock != true)
                    throw new InvalidDataException("O manifesto do backup não corresponde aos perfis incluídos.");
                foreach (var dockEntry in profile.Entries)
                {
                    if (dockEntry is null) throw new InvalidDataException("O perfil contém um item inválido.\n" + entry.FullName);
                    if (backupManifest is { FormatVersion: >= 2 } && !string.IsNullOrWhiteSpace(dockEntry.ShortcutBackupPath)
                        && (!TryGetBackupShortcutPath(dockEntry.ShortcutBackupPath, out var cachedShortcut) || !shortcutNames.Contains(cachedShortcut)))
                        throw new InvalidDataException("O backup referencia um atalho que não está presente.\n" + dockEntry.Name);
                    if (!string.IsNullOrWhiteSpace(dockEntry.IconPath)
                        && dockEntry.IconPath.Replace('\\', '/').StartsWith("IconAssets/", StringComparison.OrdinalIgnoreCase)
                        && (!TryGetBackupIconAssetPath(dockEntry.IconPath, out var referencedAsset)
                            || !assetsInArchive.Contains(referencedAsset.Replace('\\', '/'))))
                        throw new InvalidDataException("O backup referencia um ícone que não está presente.\n" + dockEntry.IconPath);
                }
                var relativePath = System.IO.Path.GetFileName(entry.FullName);
                var staged = System.IO.Path.Combine(stagingRoot, relativePath);
                File.WriteAllText(staged, RewriteBackupIconPaths(json, stagingRoot), new UTF8Encoding(false));
                stagedFiles.Add((relativePath, staged, 3));
            }

            if (dockManifestEntry is not null)
            {
                var staged = System.IO.Path.Combine(stagingRoot, "NocturneDocks.json");
                using var input = dockManifestEntry.Open(); using var output = File.Create(staged); input.CopyTo(output);
                stagedFiles.Add(("NocturneDocks.json", staged, 4));
            }
            else
            {
                var secondaryProfiles = profileNames.Where(name => !string.Equals(name, "NocturneDock.json", StringComparison.OrdinalIgnoreCase)).ToList();
                if (secondaryProfiles.Count > 0)
                {
                    var registeredProfiles = File.Exists(manifestFile)
                        ? JsonSerializer.Deserialize<List<string>>(File.ReadAllText(manifestFile)) ?? new List<string>()
                        : new List<string>();
                    foreach (var name in secondaryProfiles)
                        if (!registeredProfiles.Contains(name, StringComparer.OrdinalIgnoreCase)) registeredProfiles.Add(name);
                    var staged = System.IO.Path.Combine(stagingRoot, "NocturneDocks.json");
                    File.WriteAllText(staged, JsonSerializer.Serialize(registeredProfiles, new JsonSerializerOptions { WriteIndented = true }), new UTF8Encoding(false));
                    stagedFiles.Add(("NocturneDocks.json", staged, 4));
                }
            }

            CommitRestoredFiles(stagedFiles, stagingRoot);
        }
        finally
        {
            try { if (Directory.Exists(stagingRoot)) Directory.Delete(stagingRoot, true); } catch { }
        }
    }
}
