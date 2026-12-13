using BecomeACount.Sim.Core;
using BecomeACount.Sim.World;

namespace BecomeACount.Sim.Data;

/// <summary>
/// Designwerte für den Startzustand (keine Quellenwerte). Pfennig je Geldeinheit der Quellen als Bruch,
/// damit nichts mit Gleitkomma gerechnet wird. Nachzutragen in docs/design/werte.md.
/// </summary>
public static class StartWerte
{
    /// <summary>Heller je Pfennig (2 Heller = 1 Pfennig).</summary>
    public const int HellerJePfennig = 2;
    /// <summary>Pfennig je Schilling.</summary>
    public const int PfennigJeSchilling = 12;
    /// <summary>Pfennig je Pfund (20 Schilling).</summary>
    public const int PfennigJePfund = 240;
    /// <summary>Pfennig je Mark Silber (Designwert, 13 1/3 Schilling; Umrechnung je Gegend verschieden).</summary>
    public const int PfennigJeMarkSilber = 160;

    /// <summary>Rechnet einen Betrag in Pfennig um (Heller werden abgerundet).</summary>
    public static long InPfennig(Betrag b) => b.Einheit switch
    {
        Geldeinheit.Pfennig => b.Wert,
        Geldeinheit.Heller => b.Wert / HellerJePfennig,
        Geldeinheit.Schilling => b.Wert * PfennigJeSchilling,
        Geldeinheit.Pfund => b.Wert * PfennigJePfund,
        Geldeinheit.MarkSilber => b.Wert * PfennigJeMarkSilber,
        _ => throw new ArgumentOutOfRangeException(nameof(b)),
    };
}

/// <summary>Parameter einer Partie. <see cref="Heimatort"/> ist der Schlüssel (String-Id) des Heimatortes oder null.</summary>
public sealed record StartOptions(ulong Seed, int Startjahr, string? Heimatort = null);

/// <summary>Ergebnis von <see cref="StartStateBuilder.Build"/>: Zustand (null bei Fehlern) und S-Meldungen.</summary>
public sealed class StartBuildResult
{
    internal StartBuildResult(SimState? state, IReadOnlyList<DataDiagnostic> diagnostics) { State = state; Diagnostics = diagnostics; }
    /// <summary>Startzustand; null, sobald ein Fehler vorliegt.</summary>
    public SimState? State { get; }
    /// <summary>Meldungen, nach Code und Id sortiert.</summary>
    public IReadOnlyList<DataDiagnostic> Diagnostics { get; }
    /// <summary>Gibt es einen Startzustand?</summary>
    public bool Success => State is not null;
}

/// <summary>
/// Baut aus Katalog und Seed den Startzustand (ADR 0004, Abschnitt 7). Meldungen: S001 Startjahr passt nicht zum
/// Stichjahr, S002 Oberhaupt nicht lebend, S003 Rechtsträger tot, S004 Recht erst später (Warnung); ergänzt
/// (nicht im ADR): S005 Heimatort unbekannt oder wüst.
/// <para>
/// Regel (T15, ADR 0004 N9): Der Startzustand enthält keine historische Zukunft. Todesjahre nach dem Startjahr werden
/// nicht übernommen (die Person lebt, <c>Gestorben</c> = 0); Geburt nach dem Startjahr ergibt <c>Ungeboren</c>.
/// Kein System löst etwas aus Jahreszahlen nach dem Startjahr aus; ab Spielstart entwickelt sich die Region frei.
/// </para>
/// </summary>
public static class StartStateBuilder
{
    private const string DiagFile = "start";

    /// <summary>Startzustand bauen. Verbraucht den Haupt-Zufallsstrom nicht; Spannen kommen aus abgeleiteten Strömen.</summary>
    public static StartBuildResult Build(ContentCatalog catalog, StartOptions options)
    {
        var diags = new List<DataDiagnostic>();
        int jahr = options.Startjahr;

        void Err(string code, string? id, string text) => diags.Add(new(code, DiagnosticSeverity.Fehler, DiagFile, "$", id, text));

        // S001: Format v1 kennt ein Stichjahr je Region (offene Frage 8).
        foreach (var r in catalog.Regionen)
            if (r.Stichjahr != jahr)
                Err("S001", r.Key, $"Startjahr {jahr} passt nicht zum Stichjahr {r.Stichjahr} der Region (Format v1: ein Stichjahr je Region).");

        bool Tot(PersonId p) => p.Value != 0 && catalog.Person(p).Gestorben is { } g && g.Wert <= jahr;
        bool Ungeboren(PersonId p) => p.Value != 0 && catalog.Person(p).Geboren.Wert > jahr;
        bool NichtLebend(PersonId p) => Tot(p) || Ungeboren(p);
        string Grund(PersonId p) => Ungeboren(p) ? $"noch nicht geboren (geboren {catalog.Person(p).Geboren.Wert})" : "schon tot";

        // S002: Oberhaupt muss zum Startjahr geboren und noch nicht gestorben sein. Tod im Startjahr zählt als tot.
        foreach (var h in catalog.Haeuser)
            if (h.Oberhaupt is { } o)
            {
                var p = catalog.Person(o);
                if (p.Geboren.Wert > jahr) Err("S002", h.Key, $"Oberhaupt {p.Key} ist {jahr} noch nicht geboren (geboren {p.Geboren.Wert}).");
                else if (Tot(o)) Err("S002", h.Key, $"Oberhaupt {p.Key} ist {jahr} schon tot (gestorben {p.Gestorben!.Value.Wert}).");
            }

        // S003: Inhaber und Herr dürfen zum Startjahr weder tot noch ungeboren sein (analog S002).
        foreach (var r in catalog.Rechte)
        {
            if (r.Inhaber.Art == RechtstraegerArt.Person && NichtLebend(new PersonId(r.Inhaber.Value)))
                Err("S003", r.Key, $"Inhaber {catalog.Person(new PersonId(r.Inhaber.Value)).Key} ist {jahr} {Grund(new PersonId(r.Inhaber.Value))}.");
            if (r.Herr is { Art: RechtstraegerArt.Person } herr && NichtLebend(new PersonId(herr.Value)))
                Err("S003", r.Key, $"Herr {catalog.Person(new PersonId(herr.Value)).Key} ist {jahr} {Grund(new PersonId(herr.Value))}.");
            if (r.Seit is { } seit && seit.Wert > jahr)
                diags.Add(new("S004", DiagnosticSeverity.Warnung, DiagFile, "$", r.Key,
                    $"Recht gilt erst seit {seit.Wert}, nach dem Startjahr {jahr}; es startet inaktiv."));
        }

        OrtId heimat = default;
        if (options.Heimatort is { } key)
        {
            if (!catalog.TryGetOrt(key, out heimat))
                Err("S005", key, $"Heimatort \"{key}\" ist nicht im Katalog.");
            else if (catalog.Ort(heimat).Zustand == SiedlungsZustand.Wuest)
                Err("S005", key, $"Heimatort \"{key}\" ist wüst und nicht bewohnbar.");
        }

        var sorted = diags.OrderBy(d => d.Code, StringComparer.Ordinal).ThenBy(d => d.EntryId, StringComparer.Ordinal)
            .ThenBy(d => d.Message, StringComparer.Ordinal).ToList();
        if (sorted.Any(d => d.Severity == DiagnosticSeverity.Fehler)) return new StartBuildResult(null, sorted);

        var state = new SimState
        {
            Date = GameDate.Start(jahr),
            Random = new DeterministicRandom(options.Seed),   // bleibt beim Aufbau unberührt
            Seed = options.Seed,
            Startjahr = jahr,
            Heimatort = heimat,
            ContentHash = catalog.ContentHash,
        };

        foreach (var o in catalog.Orte)
            state.Orte.Add(new OrtState
            {
                Id = o.Id,
                // Vorläufig gleichverteilt gezogen (ADR 0004, offene Frage 4); Strom hängt nur von Seed, Objekt und Feld ab.
                Einwohner = o.Einwohner?.Sample(options.Seed, o.Key, "einwohner") ?? 0,
                Hufen = o.Hufen?.Sample(options.Seed, o.Key, "hufen") ?? 0,
                Zustand = o.Zustand,
            });

        foreach (var h in catalog.Haeuser)
            state.Haeuser.Add(new HausState { Id = h.Id, Oberhaupt = h.Oberhaupt ?? default, Stand = h.Stand });

        foreach (var p in catalog.Personen)
        {
            var ps = new PersonState
            {
                Id = p.Id,
                Geschlecht = p.Geschlecht,
                Geboren = p.Geboren.Wert,   // Unsicherheitsgrenzen bleiben im Katalog
                Lebensstand = p.Geboren.Wert > jahr ? Lebensstand.Ungeboren : Tot(p.Id) ? Lebensstand.Tot : Lebensstand.Lebt,
                Gestorben = Tot(p.Id) ? p.Gestorben!.Value.Wert : 0,   // Tod nach dem Startjahr nicht übernehmen
                Haus = p.Haus ?? default,
                Vater = p.Vater ?? default,
                Mutter = p.Mutter ?? default,
                Residenz = p.Residenz ?? default,
                Stellung = p.Stellung,
            };
            ps.Ehepartner.AddRange(p.Ehepartner.OrderBy(e => e.Value));
            state.Personen.Add(ps);
        }

        foreach (var r in catalog.Rechte)
            state.Rechte.Add(new RechtState
            {
                Id = r.Id,
                Inhaber = r.Inhaber,
                Herr = r.Herr,
                Form = r.Form,
                AnteilPromille = r.AnteilPromille,
                PfandsummePfennig = r.Pfandsumme is { } b ? StartWerte.InPfennig(b) : 0,
                Aktiv = r.Seit is not { } s || s.Wert <= jahr,
            });

        // Zähler für im Spiel entstehende Objekte beginnen hinter der höchsten geladenen Id.
        state.NextOrtId = catalog.Orte.Length + 1;
        state.NextHausId = catalog.Haeuser.Length + 1;
        state.NextPersonId = catalog.Personen.Length + 1;
        state.NextRechtId = catalog.Rechte.Length + 1;
        return new StartBuildResult(state, sorted);
    }
}
