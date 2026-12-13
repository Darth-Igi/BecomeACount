using System.Text;
using BecomeACount.Sim.Commands;
using BecomeACount.Sim.Core;
using BecomeACount.Sim.Data;
using BecomeACount.Sim.Persistence;
using BecomeACount.Sim.World;
using BecomeACount.Sim.Tests.Data;

namespace BecomeACount.Sim.Tests.Persistence;

/// <summary>Hilfen für die Spielstand-Tests (T13): feste Metadaten, Speichern und Laden im Speicher, Testzustände.</summary>
internal static class SaveTestSupport
{
    public static readonly SaveMetadata Meta = new("Testslot", "2026-12-13T18:04:00Z", 41200);

    public static byte[] Save(Simulation sim, bool compress = false)
    {
        using var ms = new MemoryStream();
        SaveFormat.Write(sim, Meta, ms, compress);
        return ms.ToArray();
    }

    public static string Json(Simulation sim) => Encoding.UTF8.GetString(Save(sim));

    public static SaveLoadResult Load(byte[] bytes, ContentCatalog? catalog = null)
    {
        using var ms = new MemoryStream(bytes);
        return SaveFormat.Read(ms, catalog);
    }

    public static SaveLoadResult Load(string json, ContentCatalog? catalog = null) => Load(Encoding.UTF8.GetBytes(json), catalog);

    public static Simulation LoadOrFail(byte[] bytes, ContentCatalog? catalog = null)
    {
        var r = Load(bytes, catalog);
        Assert.True(r.Success, string.Join("\n", r.Diagnostics.Select(d => $"{d.Code} {d.JsonPath} {d.Message}")));
        return r.Simulation!;
    }

    /// <summary>Ersetzt genau eine Fundstelle; der Test scheitert, wenn der Text nicht vorkommt (kein stilles Nichtstun).</summary>
    public static string Edit(string json, string alt, string neu)
    {
        int i = json.IndexOf(alt, StringComparison.Ordinal);
        Assert.True(i >= 0, $"Text nicht gefunden: {alt}");
        return json.Remove(i, alt.Length).Insert(i, neu);
    }

    public static string EditRegex(string json, string pattern, string neu)
    {
        var rx = new System.Text.RegularExpressions.Regex(pattern);
        Assert.True(rx.IsMatch(json), $"Muster nicht gefunden: {pattern}");
        return rx.Replace(json, neu, 1);
    }

    public static ContentCatalog Cat(Dictionary<string, string>? files = null) =>
        ContentLoader.LoadOrThrow(new InMemoryDataSource(files ?? TestData.Valid()));

    /// <summary>Startzustand aus den Testdaten mit einem Haushalt und einigen Befehlen.</summary>
    public static Simulation Wetterau(ContentCatalog? catalog = null, ulong seed = 42)
    {
        catalog ??= Cat();
        var state = StartStateBuilder.Build(catalog, new StartOptions(seed, 1250, "ort-trais")).State!;
        state.Households.Add(new Household { Id = 1, Name = "Familia des Spielers", Pfennig = 240, GetreideScheffel = 40, Morgen = 30, Koepfe = 6, ZinsPfennig = 60 });
        var sim = new Simulation(state, catalog);
        for (int jahr = 1; jahr < 30; jahr += 3)
        {
            long tick = (long)jahr * GameDate.DaysPerYear + 100;
            sim.Enqueue(new VerkaufeGetreide(tick, 1, 1, 20, 6));
            sim.Enqueue(new VerkaufeGetreide(tick, 0, 1, 5, 7));
        }
        return sim;
    }

    /// <summary>Befehlsfolge wie im T02-Harness: über 150 Jahre verteilt, mehrere im selben Tick, absichtlich falsch herum eingereiht.</summary>
    public static Simulation Harness(ulong seed)
    {
        var sim = Simulation.CreatePrototype(seed);
        for (int jahr = 1; jahr < 150; jahr += 7)
        {
            long tick = (long)jahr * GameDate.DaysPerYear + 100;
            sim.Enqueue(new VerkaufeGetreide(tick, 2, 1, 5, 7));
            sim.Enqueue(new VerkaufeGetreide(tick, 1, 1, 20, 6));
            sim.Enqueue(new VerkaufeGetreide(tick + 200, 0, 1, 15, 5));
        }
        return sim;
    }

    /// <summary>Speichert und lädt im Speicher (komprimiert, wie im Spiel).</summary>
    public static Simulation RoundTrip(Simulation sim, ContentCatalog? catalog = null) => LoadOrFail(Save(sim, compress: true), catalog);

    public static string? FindDataDir()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            var candidate = Path.Combine(dir.FullName, "data");
            if (Directory.Exists(Path.Combine(candidate, "schema"))) return candidate;
            dir = dir.Parent;
        }
        return null;
    }
}

/// <summary>Zeichnet Namen, Typen und Verschachtelung der Schreibaufrufe auf (ohne Werte und Listenlängen).</summary>
internal sealed class StructureRecorder : IStateWriter, IAufzaehlungsSenke
{
    /// <summary>Typen der über <c>Enum</c> geschriebenen Aufzählungen.</summary>
    public readonly HashSet<Type> EnumTypes = new();
    public void Aufzaehlung(Type type) => EnumTypes.Add(type);

    public readonly List<string> Entries = new();
    public readonly HashSet<string> Names = new(StringComparer.Ordinal);

    /// <summary>Vollständige Pfade (<c>personen/ehepartner</c>); namenlose Listenelemente fügen kein Segment hinzu.</summary>
    public readonly HashSet<string> Paths = new(StringComparer.Ordinal);
    private readonly List<string> _scope = new();

    private void Add(string kind, string name)
    {
        Entries.Add(kind + ":" + name);
        if (name.Length > 0) { Names.Add(name); Paths.Add(string.Join("/", _scope.Append(name))); }
    }

    private readonly Stack<bool> _pushed = new();
    private void Push(string name) { _pushed.Push(name.Length > 0); if (name.Length > 0) _scope.Add(name); }
    private void Pop() { if (_pushed.Pop()) _scope.RemoveAt(_scope.Count - 1); }

    public void BeginObject(string name) { Add("O", name); Push(name); }
    public void EndObject() { Entries.Add("/O"); Pop(); }
    public void BeginList(string name, int count) { Add("L", name); Push(name); }
    public void EndList() { Entries.Add("/L"); Pop(); }
    public void Int(string name, long value) => Add("I", name);
    public void UInt(string name, ulong value) => Add("U", name);
    public void Bool(string name, bool value) => Add("B", name);
    public void String(string name, string value) => Add("S", name);
    public void Ref(string name, RefKind kind, int id) => Add("R" + (int)kind, name);

    /// <summary>Hash über die aufgezeichnete Struktur (der Beispielzustand hat je Liste genau ein Element).</summary>
    public ulong Fingerprint()
    {
        var h = new StateHasher();
        h.Add(Entries.Count);
        foreach (var e in Entries) h.Add(e);
        foreach (var e in StateSchema.AufzaehlungsEintraege()) h.Add(e);   // T17: Aufzählungswerte
        return h.Value;
    }
}
