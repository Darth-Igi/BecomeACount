using System.Collections.Immutable;

namespace BecomeACount.Sim.Data;

/// <summary>Quelle der Inhaltsdateien: Dateisystem, Speicher (Tests) oder ein Engine-Pfad (im Frontend).</summary>
public interface IDataSource
{
    /// <summary>Alle Dateipfade relativ zu data/, mit '/' getrennt. Reihenfolge beliebig, der Loader sortiert.</summary>
    IReadOnlyList<string> ListFiles();

    /// <summary>Inhalt einer Datei (Pfad wie aus <see cref="ListFiles"/>).</summary>
    ReadOnlyMemory<byte> ReadFile(string relativePath);
}

/// <summary>Liest Dateien aus einem Verzeichnis auf der Platte (rekursiv, nur *.json).</summary>
public sealed class FileSystemDataSource(string dataRoot) : IDataSource
{
    /// <inheritdoc />
    public IReadOnlyList<string> ListFiles()
    {
        var root = Path.GetFullPath(dataRoot);
        if (!Directory.Exists(root)) return Array.Empty<string>();
        var list = new List<string>();
        foreach (var f in Directory.EnumerateFiles(root, "*.json", SearchOption.AllDirectories))
            list.Add(Path.GetRelativePath(root, f).Replace('\\', '/'));
        return list;
    }

    /// <inheritdoc />
    public ReadOnlyMemory<byte> ReadFile(string relativePath) =>
        File.ReadAllBytes(Path.Combine(Path.GetFullPath(dataRoot), relativePath));
}

/// <summary>Dateien aus dem Speicher (Pfad zu Text), vor allem für Tests.</summary>
public sealed class InMemoryDataSource(IReadOnlyDictionary<string, string> files) : IDataSource
{
    /// <inheritdoc />
    public IReadOnlyList<string> ListFiles() => files.Keys.ToList();

    /// <inheritdoc />
    public ReadOnlyMemory<byte> ReadFile(string relativePath) =>
        files.TryGetValue(relativePath, out var text)
            ? System.Text.Encoding.UTF8.GetBytes(text)
            : throw new FileNotFoundException(relativePath);
}

/// <summary>Schweregrad einer Meldung.</summary>
public enum DiagnosticSeverity
{
    /// <summary>Verhindert das Laden.</summary>
    Fehler = 1,
    /// <summary>Hinweis, Laden bleibt möglich.</summary>
    Warnung = 2,
}

/// <summary>Eine Meldung des Loaders (Code, Datei, JSON-Pfad, Text auf Deutsch).</summary>
public sealed record DataDiagnostic(
    string Code, DiagnosticSeverity Severity, string File, string JsonPath, string? EntryId, string Message)
{
    /// <summary>Eine Zeile: Datei, Pfad, Code, Id, Text.</summary>
    public override string ToString() => $"{File} {JsonPath} [{Code}] {(EntryId is null ? "" : EntryId + ": ")}{Message}";
}

/// <summary>Ladefehler mit allen Meldungen.</summary>
public sealed class DataLoadException(IReadOnlyList<DataDiagnostic> diagnostics) : Exception(BuildMessage(diagnostics))
{
    /// <summary>Alle Meldungen, sortiert.</summary>
    public IReadOnlyList<DataDiagnostic> Diagnostics { get; } = diagnostics;

    private static string BuildMessage(IReadOnlyList<DataDiagnostic> d)
    {
        int errors = d.Count(x => x.Severity == DiagnosticSeverity.Fehler);
        var lines = d.Take(20).Select(x => x.ToString());
        return $"Inhaltsdaten fehlerhaft ({errors} Fehler, {d.Count - errors} Warnungen):\n" + string.Join("\n", lines);
    }
}

/// <summary>Optionen des Loaders.</summary>
public sealed record DataLoadOptions(int MaxDiagnostics = 500, bool WarningsAsErrors = false);

/// <summary>Ergebnis des Ladens: Katalog (nur ohne Fehler) und alle Meldungen.</summary>
public sealed class DataLoadResult(ContentCatalog? catalog, IReadOnlyList<DataDiagnostic> diagnostics)
{
    /// <summary>Null, sobald ein Fehler vorliegt (keine Teilladung).</summary>
    public ContentCatalog? Catalog { get; } = catalog;
    /// <summary>Fehler und Warnungen, nach Datei und JSON-Pfad sortiert.</summary>
    public IReadOnlyList<DataDiagnostic> Diagnostics { get; } = diagnostics;
    /// <summary>Wahr, wenn ein Katalog vorliegt.</summary>
    public bool Success => Catalog is not null;
}
