using System.Reflection;
using BecomeACount.Sim.Commands;
using BecomeACount.Sim.Core;
using BecomeACount.Sim.Data;
using BecomeACount.Sim.Persistence;
using BecomeACount.Sim.World;
using Xunit.Abstractions;

namespace BecomeACount.Sim.Tests.Persistence;

/// <summary>T13 (ADR 0006, Abschnitte 6 und 9): Strukturfingerabdruck und Abdeckung der Feldliste.</summary>
public class StrukturWaechterTests
{
    private readonly ITestOutputHelper _out;

    public StrukturWaechterTests(ITestOutputHelper output) => _out = output;

    /// <summary>Beispielzustand mit je einem Element in jeder Liste und allen optionalen Feldern gesetzt.</summary>
    internal static SimState Beispiel()
    {
        var s = new SimState { Date = new GameDate(1251, 5), Random = new DeterministicRandom(99), Tick = 369, Seed = 42, Startjahr = 1250,
            ContentHash = 0xABCDEF, Heimatort = new OrtId(1), NextEventId = 7, NextCommandSerial = 3, NextOrtId = 2, NextHausId = 2,
            NextPersonId = 3, NextRechtId = 2, NextPersonErzeugung = 2, NextRechtErzeugung = 2 };
        s.Households.Add(new Household { Id = 1, Name = "H", Pfennig = 1, GetreideScheffel = 2, Morgen = 3, Koepfe = 4, ZinsPfennig = 5,
            UnbezahlteZinsen = 6, Mahnstufe = Mahnstufe.Busse, SchuldPfennig = 7, FristEndeTick = 8 });
        s.Orte.Add(new OrtState { Id = new OrtId(1), Einwohner = 100, Hufen = 10, Zustand = SiedlungsZustand.Teilwuest });
        s.Haeuser.Add(new HausState { Id = new HausId(1), Oberhaupt = new PersonId(1), Stand = Stand.Herr });
        var p = new PersonState { Id = new PersonId(1), Erzeugung = 1, Geschlecht = Geschlecht.Weiblich, Geboren = 1200, Lebensstand = Lebensstand.Tot,
            Gestorben = 1249, Haus = new HausId(1), Vater = new PersonId(2), Mutter = new PersonId(2), Residenz = new OrtId(1), Stellung = Stellung.Ritter };
        p.Ehepartner.Add(new PersonId(2));
        s.Personen.Add(p);
        s.Personen.Add(new PersonState { Id = new PersonId(2), Geschlecht = Geschlecht.Maennlich, Geboren = 1190 });
        s.Rechte.Add(new RechtState { Id = new RechtId(1), Erzeugung = 1, Inhaber = new Rechtstraeger(RechtstraegerArt.Person, 1),
            Herr = new Rechtstraeger(RechtstraegerArt.Haus, 1), Form = Besitzform.Pfand, AnteilPromille = 500, PfandsummePfennig = 9, Aktiv = true });
        s.PendingCommands.Add(new QueuedCommand(1, new VerkaufeGetreide(400, 1, 1, 2, 3)));
        s.PendingCommands.Add(new QueuedCommand(2, new VerkaufeGetreide(400, 2, 1, 2, 3)));
        s.Chronik.Add(new ChronikEintrag(1, 5, 2, 3));
        return s;
    }

    /// <summary>Struktur, aufgezeichnet an einem Beispielzustand mit genau einem Element je Liste (zwei Befehle und Personen werden gleich aufgezeichnet).</summary>
    private static StructureRecorder Aufzeichnen(SimState s)
    {
        var rec = new StructureRecorder();
        s.Write(rec);
        return rec;
    }

    [Fact]
    public void Strukturfingerabdruck_AendertSichNurMitVersionssprung()
    {
        var s = Beispiel();
        // Ein Element je Liste für die Struktur: überzählige Elemente entfernen.
        s.Personen.RemoveAt(1);
        s.PendingCommands.RemoveAt(1);
        ulong fp = Aufzeichnen(s).Fingerprint();
        _out.WriteLine($"Strukturfingerabdruck: 0x{fp:X16} (SaveFormat.Version {SaveFormat.Version})");
        Assert.True(SaveFormat.StructureFingerprint == fp,
            $"Die Feldstruktur von SimState.Write hat sich geändert (Fingerabdruck 0x{fp:X16}, hinterlegt 0x{SaveFormat.StructureFingerprint:X16}). " +
            "Nach ADR 0006 Abschnitt 6 und N7 (gilt auch für neue oder geänderte Werte gespeicherter Aufzählungen, siehe StateSchema.Aufzaehlungen): " +
            "1. SaveFormat.Version erhöhen. 2. Migration schreiben (bei bloß neuem Aufzählungswert: Identität). 3. SaveFormat.StructureFingerprint auf den neuen Wert setzen. " +
            "Zahlenwerte bestehender Aufzählungseinträge nie neu vergeben oder entfernen.");
    }

    [Fact]
    public void Aufzaehlungen_ListeIstVollstaendig()
    {
        var rec = Aufzeichnen(Beispiel());
        var erwartet = new HashSet<Type>(rec.EnumTypes) { typeof(RefKind) };   // RefKind steckt in den Verweisen
        var liste = StateSchema.Aufzaehlungen.ToHashSet();
        Assert.True(erwartet.SetEquals(liste),
            "StateSchema.Aufzaehlungen weicht von den in Write geschriebenen Aufzählungen ab. Fehlend: " +
            string.Join(", ", erwartet.Except(liste).Select(t => t.Name)) + "; überzählig: " + string.Join(", ", liste.Except(erwartet).Select(t => t.Name)));
        Assert.Equal(liste.Count, StateSchema.Aufzaehlungen.Count);   // keine Doppelten
        Assert.All(liste, t => Assert.True(t.IsEnum));
    }

    [Fact]
    public void Fingerabdruck_ErfasstAufzaehlungswerte()
    {
        var eintraege = StateSchema.AufzaehlungsEintraege().ToList();
        Assert.Contains("Lebensstand".Insert(0, "E:"), eintraege);
        Assert.Contains("Tot=" + (int)Lebensstand.Tot, eintraege);
        Assert.Contains("Haushalt=6", eintraege);
        Assert.Contains("Graf=9", eintraege);
    }

    [Fact]
    public void Fingerabdruck_HaengtNichtVonWertenAb()
    {
        var a = Beispiel();
        var b = Beispiel();
        b.Households[0].Pfennig = 12345; b.Tick = 1; b.Rechte[0].Herr = null; b.Haeuser[0].Stand = null; b.Personen[0].Stellung = null;
        Assert.Equal(Aufzeichnen(a).Fingerprint(), Aufzeichnen(b).Fingerprint());   // auch null-Felder schreiben dieselbe Struktur
    }

    // ---- Abdeckung: jede öffentliche Eigenschaft steht in Write oder in StateSchema.Ausgenommen

    private static readonly Dictionary<string, string> Alias = new()
    {
        ["SimState.Date"] = "datum", ["SimState.Random"] = "zufall", ["SimState.Households"] = "haushalte",
        ["SimState.PendingCommands"] = "befehle", ["SimState.NextEventId"] = "naechsteEreignisId",
        ["SimState.NextCommandSerial"] = "naechsteBefehlsnummer", ["SimState.NextOrtId"] = "naechsteOrtId",
        ["SimState.NextHausId"] = "naechsteHausId", ["SimState.NextPersonId"] = "naechstePersonId",
        ["SimState.NextRechtId"] = "naechsteRechtId", ["SimState.NextPersonErzeugung"] = "naechstePersonErzeugung",
        ["SimState.NextRechtErzeugung"] = "naechsteRechtErzeugung",
        ["QueuedCommand.Serial"] = "nummer", ["QueuedCommand.Command"] = "typ",
        ["VerkaufeGetreide.ExecuteAtTick"] = "tick", ["VerkaufeGetreide.Sequence"] = "sequenz", ["VerkaufeGetreide.HouseholdId"] = "haushalt",
        ["VerkaufeGetreide.PfennigJeScheffel"] = "pfennigJeScheffel",
    };

    private static string Camel(string n) => char.ToLowerInvariant(n[0]) + n[1..];

    [Fact]
    public void Abdeckung_JedeOeffentlicheEigenschaft_StehtInWriteOderInDerAusnahmeliste()
    {
        var pfade = Aufzeichnen(Beispiel()).Paths;
        // Je Typ: die Pfadpräfixe, unter denen seine Felder stehen (SimState: Wurzel, partie, datum).
        var raum = new Dictionary<Type, string[]>
        {
            [typeof(SimState)] = new[] { "", "partie/", "datum/" }, [typeof(Household)] = new[] { "haushalte/" },
            [typeof(OrtState)] = new[] { "orte/" }, [typeof(HausState)] = new[] { "haeuser/" }, [typeof(PersonState)] = new[] { "personen/" },
            [typeof(RechtState)] = new[] { "rechte/" }, [typeof(ChronikEintrag)] = new[] { "chronik/" },
            [typeof(QueuedCommand)] = new[] { "befehle/" }, [typeof(VerkaufeGetreide)] = new[] { "befehle/" },
        };
        foreach (var t in raum.Keys)
        {
            // Pfade dieses Typs: Präfix gefolgt von genau einem Segment (Wurzel: ohne "/").
            bool Geschrieben(string name) => raum[t].Any(pre => pfade.Contains(pre + name));
            foreach (var p in t.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                string key = t.Name + "." + p.Name;
                if (StateSchema.Ausgenommen.ContainsKey(key))
                {
                    Assert.False(Geschrieben(Alias.GetValueOrDefault(key, Camel(p.Name))), $"{key} steht in der Ausnahmeliste und wird trotzdem geschrieben.");
                    continue;
                }
                string name = Alias.GetValueOrDefault(key, Camel(p.Name));
                Assert.True(Geschrieben(name), $"{key} fehlt in Write (erwartet \"{name}\"). In Write aufnehmen oder in StateSchema.Ausgenommen begründen.");
            }
        }
    }

    [Fact]
    public void Ausnahmeliste_EnthaeltNurExistierendeEigenschaften_MitBegruendung()
    {
        foreach (var (key, grund) in StateSchema.Ausgenommen)
        {
            var teile = key.Split('.');
            Assert.Equal(2, teile.Length);
            Assert.NotNull(typeof(SimState).Assembly.GetType("BecomeACount.Sim.World." + teile[0])?.GetProperty(teile[1]));
            Assert.False(string.IsNullOrWhiteSpace(grund));
        }
    }

    // ---- Mutation: jedes Feld ändern, der Hash muss sich ändern

    private static object? Andere(Type t, object? alt)
    {
        var u = Nullable.GetUnderlyingType(t);
        if (u is not null) return Andere(u, alt ?? Activator.CreateInstance(u));
        if (t == typeof(int)) return (int)alt! + 1;
        if (t == typeof(long)) return (long)alt! + 1;
        if (t == typeof(ulong)) return (ulong)alt! + 1;
        if (t == typeof(bool)) return !(bool)alt!;
        if (t == typeof(string)) return (string)alt! + "x";
        if (t.IsEnum) return Enum.GetValues(t).Cast<object>().First(v => !v.Equals(alt));
        if (t == typeof(Rechtstraeger)) return new Rechtstraeger(RechtstraegerArt.Haus, ((Rechtstraeger)alt!).Value + 1);
        if (t.IsValueType && t.GetProperty("Value") is { } pv && pv.PropertyType == typeof(int))
            return Activator.CreateInstance(t, (int)pv.GetValue(alt)! + 7);
        return null;
    }

    [Fact]
    public void Mutation_JedesFeldAendertDenHash()
    {
        ulong basis = Beispiel().ComputeHash();
        int geprueft = 0;

        void Pruefe(string name, Action<SimState> mutiere)
        {
            var s = Beispiel();
            mutiere(s);
            Assert.True(basis != s.ComputeHash(), $"Hash ignoriert {name}");
            geprueft++;
        }

        // Skalare Eigenschaften per Reflexion an SimState und an je einem Objekt jeder Liste.
        var ziele = new (string Name, Func<SimState, object> Ziel)[]
        {
            ("SimState", s => s), ("Household", s => s.Households[0]), ("OrtState", s => s.Orte[0]), ("HausState", s => s.Haeuser[0]),
            ("PersonState", s => s.Personen[0]), ("RechtState", s => s.Rechte[0]),
        };
        foreach (var (typName, ziel) in ziele)
        {
            var typ = ziel(Beispiel()).GetType();
            foreach (var p in typ.GetProperties(BindingFlags.Public | BindingFlags.Instance).Where(p => p.SetMethod is not null))
            {
                if (StateSchema.Ausgenommen.ContainsKey(typName + "." + p.Name)) continue;
                if (p.Name is "Date" or "Random") continue;   // eigens unten
                var neu = Andere(p.PropertyType, p.GetValue(ziel(Beispiel())));
                if (neu is null) continue;   // Listen: eigens unten
                Pruefe($"{typName}.{p.Name}", s => p.SetValue(ziel(s), neu));
            }
        }
        Pruefe("SimState.Date.Year", s => s.Date = new GameDate(s.Date.Year + 1, s.Date.DayOfYear));
        Pruefe("SimState.Date.DayOfYear", s => s.Date = new GameDate(s.Date.Year, s.Date.DayOfYear + 1));
        Pruefe("SimState.Random", s => s.Random.NextULong());
        Pruefe("PersonState.Ehepartner", s => s.Personen[0].Ehepartner.Add(new PersonId(1)));
        Pruefe("PersonState.Ehepartner[0]", s => s.Personen[0].Ehepartner[0] = new PersonId(1));
        Pruefe("Rechte.Herr", s => s.Rechte[0].Herr = null);
        Pruefe("Rechte.Herr.Art", s => s.Rechte[0].Herr = new Rechtstraeger(RechtstraegerArt.Person, 1));
        Pruefe("Haeuser.Stand", s => s.Haeuser[0].Stand = null);
        Pruefe("Personen.Stellung", s => s.Personen[0].Stellung = null);
        Pruefe("PendingCommands.Tick", s => s.PendingCommands[0] = s.PendingCommands[0] with { Command = new VerkaufeGetreide(401, 1, 1, 2, 3) });
        Pruefe("PendingCommands.Sequenz", s => s.PendingCommands[0] = s.PendingCommands[0] with { Command = new VerkaufeGetreide(400, 9, 1, 2, 3) });
        Pruefe("PendingCommands.Haushalt", s => s.PendingCommands[0] = s.PendingCommands[0] with { Command = new VerkaufeGetreide(400, 1, 2, 2, 3) });
        Pruefe("PendingCommands.Scheffel", s => s.PendingCommands[0] = s.PendingCommands[0] with { Command = new VerkaufeGetreide(400, 1, 1, 3, 3) });
        Pruefe("PendingCommands.Preis", s => s.PendingCommands[0] = s.PendingCommands[0] with { Command = new VerkaufeGetreide(400, 1, 1, 2, 4) });
        Pruefe("PendingCommands.Nummer", s => s.PendingCommands[0] = s.PendingCommands[0] with { Serial = 9 });
        Pruefe("PendingCommands.Anzahl", s => s.PendingCommands.RemoveAt(1));
        Pruefe("Households.Anzahl", s => s.Households.Add(new Household { Id = 2, Name = "n" }));
        Pruefe("Chronik.Anzahl", s => s.Chronik.Add(new ChronikEintrag(2, 0, 0, 0)));
        Pruefe("Chronik.Tick", s => s.Chronik[0] = s.Chronik[0] with { Tick = 6 });
        Pruefe("Chronik.Typ", s => s.Chronik[0] = s.Chronik[0] with { Typ = 3 });
        Pruefe("Chronik.Wert", s => s.Chronik[0] = s.Chronik[0] with { Wert = 4 });
        Pruefe("Orte.Anzahl", s => s.Orte.Add(new OrtState { Id = new OrtId(2) }));
        Pruefe("Rechte.Anzahl", s => s.Rechte.Add(new RechtState { Id = new RechtId(2) }));
        Assert.True(geprueft > 60, "Zu wenige Felder geprüft: " + geprueft);
        _out.WriteLine($"{geprueft} Mutationen geprüft");
    }

    [Fact]
    public void BeispielzustandUeberstehtRoundtripOhneKatalog()
    {
        var s = Beispiel();
        // Erzeugte Objekte brauchen keinen Katalog; Beispiel() mischt Katalogobjekte (Erzeugung 0), daher eine Variante ohne diese.
        s.Orte.Clear(); s.Haeuser.Clear(); s.Personen.RemoveAt(1);
        s.Personen[0] = new PersonState { Id = new PersonId(1), Erzeugung = 1, Geschlecht = Geschlecht.Maennlich, Geboren = 1200, Haus = default, Vater = default, Mutter = default, Residenz = default };
        s.Rechte[0] = new RechtState { Id = new RechtId(1), Erzeugung = 1, Inhaber = new Rechtstraeger(RechtstraegerArt.Person, 1), Form = Besitzform.Eigen };
        s.NextOrtId = 1; s.NextHausId = 1; s.NextPersonId = 2; s.NextRechtId = 2; s.ContentHash = 0; s.Heimatort = default;
        s.Date = new GameDate(1250 + 1, 5); s.Tick = 369;
        var sim = new Simulation(s);
        var geladen = SaveTestSupport.RoundTrip(sim);
        Assert.Equal(s.ComputeHash(), geladen.State.ComputeHash());
        Assert.Equal(s.Chronik, geladen.State.Chronik);
    }
}
