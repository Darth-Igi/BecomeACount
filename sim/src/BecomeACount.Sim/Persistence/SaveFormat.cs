using System.Collections.Immutable;
using System.IO.Compression;
using System.Reflection;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using BecomeACount.Sim.Data;
using BecomeACount.Sim.World;

namespace BecomeACount.Sim.Persistence;

/// <summary>
/// Spielstandformat des Kerns (ADR 0006): kanonisches JSON (UTF-8), gzip-komprimiert, Kopf vorne. Der Kern arbeitet nur mit
/// Streams; Dateien, Slots und Sicherungskopien sind Sache des Frontends. Gleiche Bytes gelten nur für das unkomprimierte JSON.
/// </summary>
public static class SaveFormat
{
    /// <summary>Spielstandformatversion. Jede Änderung der Feldstruktur von <c>SimState.Write</c> erhöht sie und braucht eine Migration.</summary>
    public const int Version = 1;

    /// <summary>
    /// Strukturfingerabdruck zu <see cref="Version"/>: Hash über Feldnamen, Typen und Verschachtelung eines Beispielzustands sowie Namen und Zahlenwerte aller gespeicherten Aufzählungen (<c>StateSchema.Aufzaehlungen</c>)
    /// ohne Werte (Test <c>StrukturWaechterTests</c>). Ändert sich die Struktur ohne Versionssprung, schlägt der Test fehl.
    /// </summary>
    public const ulong StructureFingerprint = 0x30838264AB39080DUL;

    /// <summary>Wert des Feldes <c>format</c> in der Hülle.</summary>
    public const string FormatName = "becomeacount-spielstand";

    /// <summary>Obergrenze der entpackten Größe (Schutz vor gzip-Bomben), Designwert.</summary>
    public const long MaxJsonBytes = 64L * 1024 * 1024;

    private const int KopfPuffer = 64 * 1024;

    /// <summary>Migrationen: Eintrag i hebt Version i + 1 auf i + 2 (reine Funktionen, ADR 0006, Abschnitt 6). Bisher keine.</summary>
    private static readonly IReadOnlyList<Func<JsonObject, JsonObject>> Migrations = Array.Empty<Func<JsonObject, JsonObject>>();

    /// <summary>Version des Kerns (Assembly-Information, nur zur Anzeige).</summary>
    public static string KernVersion { get; } =
        typeof(SaveFormat).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? "0.0.0";

    // ---------------------------------------------------------------- Schreiben

    /// <summary>
    /// Schreibt den Spielstand. Nur zwischen zwei <c>Step()</c> erlaubt (sonst <see cref="InvalidOperationException"/>).
    /// <paramref name="indented"/> nur für die Fehlersuche, nie für Vergleiche.
    /// </summary>
    public static void Write(Simulation sim, SaveMetadata meta, Stream output, bool compress = true, bool indented = false)
    {
        if (sim.IsStepping) throw new InvalidOperationException("Gespeichert wird nur zwischen zwei Step()-Aufrufen.");
        var state = sim.State;
        var catalog = sim.Catalog;
        ulong hash = state.ComputeHash();
        var keys = ComputeKeys(state, catalog);   // vor dem ersten Byte: nicht speicherbare Zustände schreiben nichts

        Stream target = compress ? new GZipStream(output, CompressionLevel.Fastest, leaveOpen: true) : output;
        try
        {
            var options = new JsonWriterOptions { Indented = indented, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping, SkipValidation = false };
            using (var u = new Utf8JsonWriter(target, options))
            {
                u.WriteStartObject();
                u.WriteString("format", FormatName);
                u.WriteNumber("version", Version);

                u.WriteStartObject("kopf");
                u.WriteString("kernVersion", KernVersion);
                u.WriteNumber("tick", state.Tick);
                u.WriteNumber("jahr", state.Date.Year);
                u.WriteNumber("tagImJahr", state.Date.DayOfYear);
                u.WriteString("zustandHash", JsonStateWriter.HexText(hash));
                u.WriteStartObject("inhalt");
                u.WriteNumber("formatVersion", ContentLoader.FormatVersion);
                u.WriteString("contentHash", JsonStateWriter.HexText(state.ContentHash));
                u.WriteStartArray("regionen");
                if (catalog is not null) foreach (var r in catalog.Regionen) u.WriteStringValue(r.Key);
                u.WriteEndArray();
                u.WriteEndObject();
                u.WriteStartObject("frontend");
                u.WriteString("slot", meta.Slot);
                u.WriteString("gespeichertUtc", meta.SavedUtcIso8601);
                u.WriteNumber("spielzeitSekunden", meta.PlaytimeSeconds);
                u.WriteEndObject();
                u.WriteEndObject();

                var w = new JsonStateWriter(u);
                w.BeginObject("zustand");
                state.Write(w);
                WriteKeys(w, keys);
                w.EndObject();

                u.WriteEndObject();
            }
        }
        finally
        {
            if (compress) target.Dispose();   // schließt gzip ab, lässt output offen
        }
    }

    private static string KeyOf(string praefix, int id, int erzeugung, Func<int, string?> catalogKey)
    {
        if (erzeugung > 0) return $"{praefix}-*{erzeugung}";
        return catalogKey(id) ?? throw new InvalidOperationException(
            $"Objekt {praefix} {id} stammt aus den Inhaltsdaten, aber die Simulation hat keinen Katalog mit diesem Eintrag; Spielstand nicht speicherbar.");
    }

    /// <summary>Schlüsseltabellen: <c>schluessel.&lt;typ&gt;[i]</c> ist die String-Id des Objekts mit Id i + 1.</summary>
    private static List<(string Name, List<string> Keys)> ComputeKeys(SimState s, ContentCatalog? c)
    {
        string? Cat<T>(ImmutableArray<T> arr, int id, Func<T, string> key) => c is not null && id >= 1 && id <= arr.Length ? key(arr[id - 1]) : null;
        return new()
        {
            ("orte", s.Orte.Select(x => KeyOf("ort", x.Id.Value, 0, id => Cat(c?.Orte ?? default, id, d => d.Key))).ToList()),
            ("haeuser", s.Haeuser.Select(x => KeyOf("haus", x.Id.Value, 0, id => Cat(c?.Haeuser ?? default, id, d => d.Key))).ToList()),
            ("personen", s.Personen.Select(x => KeyOf("person", x.Id.Value, x.Erzeugung, id => Cat(c?.Personen ?? default, id, d => d.Key))).ToList()),
            ("rechte", s.Rechte.Select(x => KeyOf("recht", x.Id.Value, x.Erzeugung, id => Cat(c?.Rechte ?? default, id, d => d.Key))).ToList()),
        };
    }

    private static void WriteKeys(IStateWriter w, List<(string Name, List<string> Keys)> tables)
    {
        w.BeginObject("schluessel");
        foreach (var (name, keys) in tables)
        {
            w.BeginList(name, keys.Count);
            foreach (var k in keys) w.String("", k);
            w.EndList();
        }
        w.EndObject();
    }

    // ---------------------------------------------------------------- Lesen

    /// <summary>
    /// Liest nur den Kopf (für das Lademenü). Entpackt höchstens die ersten 64 KiB. Fehler als <see cref="SaveException"/>
    /// (L001, L002, L003, L010).
    /// </summary>
    public static SaveHeader ReadHeader(Stream input)
    {
        byte[] prefix = new byte[KopfPuffer];
        int n = 0;
        try
        {
            using var decoded = Decode(input);
            while (n < prefix.Length)
            {
                int got = decoded.Read(prefix, n, prefix.Length - n);
                if (got == 0) break;
                n += got;
            }
        }
        catch (InvalidDataException) when (n > 0) { /* abgeschnitten: der Kopf steht vorne, reicht oft */ }
        catch (Exception e) when (e is InvalidDataException or IOException) { throw new SaveException("L001", "$", "Datei nicht lesbar: " + e.Message); }

        int version = 0;
        bool formatOk = false;
        var reader = new Utf8JsonReader(prefix.AsSpan(0, n), isFinalBlock: n < prefix.Length, default);
        try
        {
            if (!reader.Read() || reader.TokenType != JsonTokenType.StartObject) throw new SaveException("L001", "$", "Kein JSON-Objekt.");
            while (reader.Read())
            {
                if (reader.TokenType != JsonTokenType.PropertyName || reader.CurrentDepth != 1) continue;
                if (reader.ValueTextEquals("format"))
                {
                    reader.Read();
                    formatOk = reader.TokenType == JsonTokenType.String && reader.ValueTextEquals(FormatName);
                }
                else if (reader.ValueTextEquals("version"))
                {
                    reader.Read();
                    if (reader.TokenType != JsonTokenType.Number || !reader.TryGetInt32(out version))
                        throw new SaveException("L010", "$.version", "version ist keine Ganzzahl.");
                }
                else if (reader.ValueTextEquals("kopf"))
                {
                    if (!formatOk) throw new SaveException("L002", "$.format", $"format fehlt oder ist nicht \"{FormatName}\".");
                    if (version > Version) throw new SaveException("L003", "$.version", $"Spielstand der Version {version}, dieser Build kennt höchstens {Version}.");
                    reader.Read();
                    if (!JsonDocument.TryParseValue(ref reader, out var doc) || doc is null)
                        throw new SaveException("L001", "$.kopf", "Kopf abgeschnitten oder zu groß.");
                    using (doc)
                    {
                        var r = JsonStateReader.Root(doc.RootElement, "$.kopf");
                        var header = ParseHeader(version, r);
                        r.CheckAllConsumed();
                        return header;
                    }
                }
                else break;   // der Kopf muss vor allem anderen stehen
            }
        }
        catch (JsonException e) { throw new SaveException("L001", "$", "Kein gültiges JSON: " + e.Message); }
        if (!formatOk) throw new SaveException("L002", "$.format", $"format fehlt oder ist nicht \"{FormatName}\".");
        throw new SaveException("L010", "$.kopf", "Pflichtfeld \"kopf\" fehlt vor dem Zustand.");
    }

    private static SaveHeader ParseHeader(int version, IStateReader kopf)
    {
        string kern = kopf.String("kernVersion");
        long tick = kopf.Int("tick");
        int jahr = kopf.Int32("jahr");
        int tag = kopf.Int32("tagImJahr");
        ulong hash = kopf.UInt("zustandHash");
        var inhalt = kopf.Object("inhalt");
        int fv = inhalt.Int32("formatVersion");
        ulong ch = inhalt.UInt("contentHash");
        var regionen = ImmutableArray.CreateBuilder<string>();
        foreach (var e in inhalt.List("regionen")) regionen.Add(e.String(""));
        var fe = kopf.Object("frontend");
        var meta = new SaveMetadata(fe.String("slot"), fe.String("gespeichertUtc"), fe.Int("spielzeitSekunden"));
        return new SaveHeader(version, kern, tick, jahr, tag, hash, fv, ch, regionen.ToImmutable(), meta);
    }

    /// <summary>
    /// Liest einen Spielstand. <paramref name="catalog"/> ist der aktuell geladene Katalog (null nur für den Prototyp ohne Inhalte).
    /// Jeder Fehler ergibt Diagnosen mit L-Code und keine Simulation (ADR 0006, Abschnitt 7).
    /// </summary>
    public static SaveLoadResult Read(Stream input, ContentCatalog? catalog) => Read(input, catalog, Version, Migrations);

    internal static SaveLoadResult Read(Stream input, ContentCatalog? catalog, int currentVersion, IReadOnlyList<Func<JsonObject, JsonObject>> migrations)
    {
        SaveHeader? header = null;
        try
        {
            byte[] json = Unpack(input);
            var doc = ParseRoot(json, out int version);
            try
            {
                if (version > currentVersion)
                    throw new SaveException("L003", "$.version", $"Spielstand der Version {version}, dieser Build kennt höchstens {currentVersion}.");
                if (version < currentVersion)
                {
                    doc.Dispose();   // nur bei Migration wird ein zweites Mal geparst
                    json = Migrate(json, version, currentVersion, migrations);
                    doc = ParseRoot(json, out _);
                }
                return ReadDocument(doc, catalog, currentVersion, ref header);
            }
            finally { doc.Dispose(); }
        }
        catch (SaveException e)
        {
            return new SaveLoadResult(null, header, new[] { new SaveDiagnostic(e.Code, e.JsonPath, e.Message) });
        }
    }

    private static SaveLoadResult ReadDocument(JsonDocument doc, ContentCatalog? catalog, int currentVersion, ref SaveHeader? header)
    {
        {
            var reader = JsonStateReader.Root(doc.RootElement, "$");
            reader.String("format");
            reader.Int("version");
            var kopf = reader.Object("kopf");
            header = ParseHeader(currentVersion, kopf);

            if (header.ContentFormatVersion != ContentLoader.FormatVersion)
                throw new SaveException("L020", "$.kopf.inhalt.formatVersion",
                    $"Inhaltsformatversion {header.ContentFormatVersion} im Spielstand, dieser Build liest {ContentLoader.FormatVersion}.");
            ulong katalogHash = catalog?.ContentHash ?? 0;
            if (header.ContentHash != katalogHash)
                throw new SaveException("L021", "$.kopf.inhalt.contentHash",
                    $"ContentHash {header.ContentHash:X16} im Spielstand, geladener Katalog {katalogHash:X16} (Inhaltsformatversion {header.ContentFormatVersion}). " +
                    "Der Spielstand gehört zu anderen Inhaltsdaten und wird nicht geladen.");
            for (int i = 0; i < header.Regionen.Length; i++)
                if (catalog is null || !catalog.TryGetRegion(header.Regionen[i], out _))
                    throw new SaveException("L022", $"$.kopf.inhalt.regionen[{i}]", $"Region \"{header.Regionen[i]}\" ist nicht im Katalog.");

            var zr = reader.Object("zustand");
            var state = SimState.Read(zr, catalog);
            CheckKeys(zr.Object("schluessel"), state, catalog);
            reader.CheckAllConsumed();
            state.ValidateRefs(reader.Refs);

            if (state.ContentHash != header.ContentHash)
                throw new SaveException("L040", "$.zustand.partie.contentHash", "ContentHash im Zustand weicht vom Kopf ab.");
            if (state.Tick != header.Tick || state.Date.Year != header.Jahr || state.Date.DayOfYear != header.TagImJahr)
                throw new SaveException("L040", "$.kopf", "Tick oder Datum im Kopf weichen vom Zustand ab.");
            ulong actual = state.ComputeHash();
            if (actual != header.ZustandHash)
                throw new SaveException("L050", "$.kopf.zustandHash",
                    $"Prüfsumme des geladenen Zustands {actual:X16} weicht vom Kopf {header.ZustandHash:X16} ab (beschädigt, bearbeitet oder Schreiber und Leser laufen auseinander).");
            return new SaveLoadResult(new Simulation(state, catalog), header, Array.Empty<SaveDiagnostic>());
        }
    }

    private static void CheckKeys(IStateReader r, SimState s, ContentCatalog? c)
    {
        List<(string Name, List<string> Keys)> expected;
        try { expected = ComputeKeys(s, c); }
        catch (InvalidOperationException e) { throw new SaveException("L031", "$.zustand.schluessel", e.Message); }
        foreach (var (name, keys) in expected)
        {
            var got = r.List(name);
            if (got.Count != keys.Count)
                throw new SaveException("L031", $"$.zustand.schluessel.{name}", $"Schlüsseltabelle \"{name}\" hat {got.Count} Einträge, der Zustand {keys.Count} Objekte.");
            for (int i = 0; i < keys.Count; i++)
            {
                string k = got[i].String("");
                if (!string.Equals(k, keys[i], StringComparison.Ordinal))
                    throw new SaveException("L031", $"$.zustand.schluessel.{name}[{i}]", $"Schlüssel \"{k}\" passt nicht zum Katalog (erwartet \"{keys[i]}\").");
            }
        }
    }

    /// <summary>Öffnet den Strom als gzip oder, wenn die ersten Bytes nicht 1F 8B sind, als unkomprimierten Text.</summary>
    private static Stream Decode(Stream input)
    {
        int b0 = input.ReadByte();
        int b1 = b0 < 0 ? -1 : input.ReadByte();
        var head = new List<byte>(2);
        if (b0 >= 0) head.Add((byte)b0);
        if (b1 >= 0) head.Add((byte)b1);
        var joined = new PrefixedStream(head.ToArray(), input);
        return b0 == 0x1F && b1 == 0x8B ? new GZipStream(joined, CompressionMode.Decompress) : joined;
    }

    private static byte[] Unpack(Stream input)
    {
        try
        {
            using var decoded = Decode(input);
            using var ms = new MemoryStream();
            byte[] buf = new byte[81920];
            int n;
            while ((n = decoded.Read(buf, 0, buf.Length)) > 0)
            {
                ms.Write(buf, 0, n);
                if (ms.Length > MaxJsonBytes) throw new SaveException("L001", "$", "Entpackte Größe über der Obergrenze.");
            }
            return ms.ToArray();
        }
        catch (Exception e) when (e is InvalidDataException or IOException)
        {
            throw new SaveException("L001", "$", "Datei nicht lesbar oder abgeschnitten: " + e.Message);
        }
    }

    /// <summary>Parst einmal und liest format und version aus dem Dokument. Der Aufrufer gibt das Dokument frei.</summary>
    private static JsonDocument ParseRoot(byte[] json, out int version)
    {
        JsonDocument? doc = null;
        try
        {
            doc = JsonDocument.Parse(json, new JsonDocumentOptions { MaxDepth = 64 });
            var root = doc.RootElement;
            if (root.ValueKind != JsonValueKind.Object) throw new SaveException("L002", "$", "Kein Spielstand: Wurzel ist kein Objekt.");
            if (!root.TryGetProperty("format", out var f) || f.ValueKind != JsonValueKind.String || f.GetString() != FormatName)
                throw new SaveException("L002", "$.format", $"format fehlt oder ist nicht \"{FormatName}\".");
            if (!root.TryGetProperty("version", out var v) || v.ValueKind != JsonValueKind.Number || !v.TryGetInt32(out version) || version < 1)
                throw new SaveException("L010", "$.version", "version fehlt oder ist keine Ganzzahl ab 1.");
            return doc;
        }
        catch (SaveException) { doc?.Dispose(); throw; }
        catch (JsonException e) { doc?.Dispose(); throw new SaveException("L001", "$", "Kein gültiges JSON: " + e.Message); }
    }

    private static byte[] Migrate(byte[] json, int from, int to, IReadOnlyList<Func<JsonObject, JsonObject>> migrations)
    {
        JsonObject node;
        try { node = JsonNode.Parse(json)!.AsObject(); }
        catch (Exception e) when (e is JsonException or InvalidOperationException) { throw new SaveException("L001", "$", "Kein gültiges JSON: " + e.Message); }
        for (int v = from; v < to; v++)
        {
            if (v - 1 >= migrations.Count)
                throw new SaveException("L004", "$.version", $"Keine Migration von Version {v} nach {v + 1}.");
            try
            {
                node = migrations[v - 1](node);
                node["version"] = v + 1;
            }
            catch (Exception e) { throw new SaveException("L004", "$.version", $"Migration von Version {v} nach {v + 1} fehlgeschlagen: {e.Message}"); }
        }
        return Encoding.UTF8.GetBytes(node.ToJsonString());
    }

    /// <summary>Lesestrom aus den schon gelesenen Anfangsbytes und dem Rest des Stroms.</summary>
    private sealed class PrefixedStream : Stream
    {
        private readonly byte[] _prefix;
        private readonly Stream _rest;
        private int _pos;

        public PrefixedStream(byte[] prefix, Stream rest) { _prefix = prefix; _rest = rest; }

        public override int Read(byte[] buffer, int offset, int count)
        {
            if (_pos < _prefix.Length)
            {
                int n = Math.Min(count, _prefix.Length - _pos);
                Array.Copy(_prefix, _pos, buffer, offset, n);
                _pos += n;
                return n;
            }
            return _rest.Read(buffer, offset, count);
        }

        public override bool CanRead => true;
        public override bool CanSeek => false;
        public override bool CanWrite => false;
        public override long Length => throw new NotSupportedException();
        public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
        public override void Flush() { }
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException();
        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
        protected override void Dispose(bool disposing) { /* der übergebene Strom gehört dem Aufrufer */ base.Dispose(disposing); }
    }
}
