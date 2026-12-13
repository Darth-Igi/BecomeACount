namespace BecomeACount.Sim.Data;

/// <summary>Phasen 5 und 6: Verweise, Zyklen, Konsistenz und Plausibilität (ADR 0004, Abschnitt 6).</summary>
internal sealed class Validator
{
    private readonly Ctx _c;
    private readonly EntrySet _s;
    private readonly Dictionary<string, RawEntry> _index;

    /// <summary>Anzeigetexte, die auf bekannte Anachronismen geprüft werden (Skill historische-quellen).</summary>
    private static readonly string[] Anachronismen =
    {
        "Reichsgraf", "Garnerben", "Grafenbare", "Reichsfürstenrat", "Hundsberg", "Ritterschlag",
    };

    public Validator(Ctx c, EntrySet s, Dictionary<string, RawEntry> index) { _c = c; _s = s; _index = index; }

    private void At(RawEntry e) { _c.File = e.File; _c.EntryId = e.Key; }
    private void Err(RawEntry e, string code, string path, string msg) { At(e); _c.Err(code, path, msg); }
    private void Warn(RawEntry e, string code, string path, string msg) { At(e); _c.Warn(code, path, msg); }

    private T? Get<T>(Ref? r) where T : RawEntry => r is { } x && _index.TryGetValue(x.Key, out var e) ? e as T : null;

    // ------------------------------------------------------------------ Phase 5

    public void CheckReferences()
    {
        foreach (var e in _s.All)
            foreach (var r in e.Refs)
            {
                var expected = r.Expected.Split('|');
                string prefix = Ids.PrefixOf(r.Key);
                if (Array.IndexOf(expected, prefix) < 0)
                    Err(e, "D041", r.Path, $"Verweis auf \"{r.Key}\" hat den falschen Typ (erwartet {Muster(expected)}).");
                else if (!_index.ContainsKey(r.Key))
                {
                    string? hint = Suggest(r.Key, expected);
                    Err(e, "D040", r.Path, $"Verweis auf unbekannte Id \"{r.Key}\" (erwartet {Muster(expected)})." +
                        (hint is null ? "" : $" Meinten Sie \"{hint}\"?"));
                }
            }

        foreach (var o in _s.Orte)
            foreach (var n in o.Nachbarn)
                if (n.Key == o.Key) Err(o, "D042", n.Path, "Selbstverweis: ein Ort ist nicht sein eigener Nachbar.");
        foreach (var p in _s.Personen)
        {
            if (p.Vater?.Key == p.Key) Err(p, "D042", p.Vater.Value.Path, "Selbstverweis: eine Person ist nicht ihr eigener Vater.");
            if (p.Mutter?.Key == p.Key) Err(p, "D042", p.Mutter.Value.Path, "Selbstverweis: eine Person ist nicht ihre eigene Mutter.");
            foreach (var e in p.Ehen)
                if (e.Key == p.Key) Err(p, "D042", e.Path, "Selbstverweis: eine Person kann nicht mit sich selbst verheiratet sein.");
        }
        foreach (var h in _s.Haeuser)
            if (h.Dienstherr?.Key == h.Key) Err(h, "D042", h.Dienstherr.Value.Path, "Selbstverweis: ein Haus ist nicht sein eigener Dienstherr.");
        foreach (var r in _s.Rechte)
            if (r.Oberrecht?.Key == r.Key) Err(r, "D042", r.Oberrecht.Value.Path, "Selbstverweis: ein Recht ist nicht sein eigenes Oberrecht.");

        if (HasErrors()) return;   // Zyklensuche setzt aufgelöste Verweise voraus

        FindCycles(_s.Personen, p => Next(p.Vater, p.Mutter), "Abstammung");
        FindCycles(_s.Haeuser, h => Next(h.Dienstherr), "dienstherr-Kette");
        FindCycles(_s.Rechte, r => Next(r.Oberrecht), "oberrecht-Kette");
    }

    private bool HasErrors() => _c.AnyError;

    private static string Muster(string[] prefixes) => string.Join(" oder ", prefixes.Select(p => p + "-*"));

    private IEnumerable<RawEntry> Next(params Ref?[] refs)
    {
        foreach (var r in refs)
            if (r is { } x && _index.TryGetValue(x.Key, out var e)) yield return e;
    }

    private void FindCycles<T>(List<T> nodes, Func<T, IEnumerable<RawEntry>> next, string what) where T : RawEntry
    {
        var state = new Dictionary<string, int>(StringComparer.Ordinal);   // 1 = in Arbeit, 2 = fertig
        var stack = new List<T>();
        var reported = new HashSet<string>(StringComparer.Ordinal);

        void Visit(T n)
        {
            state[n.Key] = 1; stack.Add(n);
            foreach (var m in next(n).OfType<T>().OrderBy(x => x.Key, StringComparer.Ordinal))
            {
                if (m.Key == n.Key) continue;   // Selbstverweis ist schon D042
                if (!state.TryGetValue(m.Key, out int st)) Visit(m);
                else if (st == 1)
                {
                    int from = stack.FindIndex(x => x.Key == m.Key);
                    var cycle = stack.Skip(from).ToList();
                    int minAt = 0;
                    for (int i = 1; i < cycle.Count; i++)
                        if (string.CompareOrdinal(cycle[i].Key, cycle[minAt].Key) < 0) minAt = i;
                    var rot = cycle.Skip(minAt).Concat(cycle.Take(minAt)).ToList();
                    string seq = string.Join(" -> ", rot.Select(x => x.Key).Append(rot[0].Key));
                    if (reported.Add(seq)) Err(rot[0], "D043", rot[0].Path, $"Zyklus in {what}: {seq}.");
                }
            }
            stack.RemoveAt(stack.Count - 1); state[n.Key] = 2;
        }

        foreach (var n in nodes.OrderBy(x => x.Key, StringComparer.Ordinal))
            if (!state.ContainsKey(n.Key)) Visit(n);
    }

    /// <summary>Ähnlichste vorhandene Id desselben Typs (Levenshtein höchstens 3), bei Gleichstand die ordinal kleinste.</summary>
    private string? Suggest(string key, string[] prefixes)
    {
        string? best = null; int bestD = 4;
        foreach (var k in _index.Keys.OrderBy(x => x, StringComparer.Ordinal))
        {
            if (Array.IndexOf(prefixes, Ids.PrefixOf(k)) < 0) continue;
            int d = Levenshtein(key, k);
            if (d < bestD) { bestD = d; best = k; }
        }
        return best;
    }

    private static int Levenshtein(string a, string b)
    {
        var prev = new int[b.Length + 1]; var cur = new int[b.Length + 1];
        for (int j = 0; j <= b.Length; j++) prev[j] = j;
        for (int i = 1; i <= a.Length; i++)
        {
            cur[0] = i;
            for (int j = 1; j <= b.Length; j++)
                cur[j] = Math.Min(Math.Min(cur[j - 1] + 1, prev[j] + 1), prev[j - 1] + (a[i - 1] == b[j - 1] ? 0 : 1));
            (prev, cur) = (cur, prev);
        }
        return prev[b.Length];
    }

    // ------------------------------------------------------------------ Phase 6

    public void CheckConsistency()
    {
        foreach (var o in _s.Orte)
        {
            var region = Get<RawRegion>(o.Region);
            if (region is { Sw: { } sw, No: { } no } &&
                (o.Lage.BreiteMikrograd < sw.BreiteMikrograd || o.Lage.BreiteMikrograd > no.BreiteMikrograd ||
                 o.Lage.LaengeMikrograd < sw.LaengeMikrograd || o.Lage.LaengeMikrograd > no.LaengeMikrograd))
                Err(o, "D015", o.Path + ".lage.koordinaten", $"Koordinate liegt außerhalb der Ausdehnung von {region.Key}.");
        }

        var nachbarn = Symmetrize(_s.Orte, o => o.Nachbarn);
        foreach (var o in _s.Orte)
            if (nachbarn[o.Key].Count == 0)
                Warn(o, "W003", o.Path, "Ort ohne Nachbarorte; er ist auf der Karte nicht angebunden.");

        var personenJeHaus = new HashSet<string>(_s.Personen.Where(p => p.Haus is not null).Select(p => p.Haus!.Value.Key), StringComparer.Ordinal);
        foreach (var h in _s.Haeuser)
        {
            if (h.Typ == HausTyp.Geschlecht && !personenJeHaus.Contains(h.Key))
                Warn(h, "W003", h.Path, "Haus (geschlecht) ohne Personen.");
            if (h.Oberhaupt is { } oh)
            {
                var person = Get<RawPerson>(oh);
                if (person is not null && person.Haus?.Key != h.Key)
                    Err(h, "D050", oh.Path, $"oberhaupt \"{oh.Key}\" gehört nicht zum Haus (haus der Person: {person.Haus?.Key ?? "keines"}).");
            }
            if (h.Stammsitz is { } ss && h.Region is { } hr && Get<RawOrt>(ss) is { } sitz && sitz.Region?.Key != hr.Key)
                Err(h, "D055", ss.Path, $"stammsitz \"{ss.Key}\" liegt in {sitz.Region?.Key}, nicht in der region \"{hr.Key}\" des Hauses.");
        }

        foreach (var p in _s.Personen)
        {
            if (p.Gestorben is { } g && g.Wert < p.Geboren.Wert)
                Err(p, "D052", p.Path + ".gestorben", $"gestorben ({g.Wert}) liegt vor geboren ({p.Geboren.Wert}).");
            CheckElternteil(p, p.Vater, Geschlecht.Maennlich, "vater", "männlich");
            CheckElternteil(p, p.Mutter, Geschlecht.Weiblich, "mutter", "weiblich");
        }

        var summen = new SortedDictionary<string, int>(StringComparer.Ordinal);
        var ersterEintrag = new Dictionary<string, RawRecht>(StringComparer.Ordinal);
        // Abweichung vom Wortlaut des ADR: Rechte, die ein anderes Recht als oberrecht nennt, sind Glieder einer
        // Afterlehen-Kette und halten dieselbe Sache zugleich; sie zählen nicht zur Anteilssumme.
        var oberrechte = new HashSet<string>(_s.Rechte.Where(x => x.Oberrecht is not null).Select(x => x.Oberrecht!.Value.Key), StringComparer.Ordinal);
        foreach (var r in _s.Rechte)
        {
            string bezug = (r.Ort ?? r.Region)?.Key ?? "";
            string gruppe = $"{(int)r.Art}|{bezug}";
            if (!oberrechte.Contains(r.Key))
            {
                summen[gruppe] = summen.GetValueOrDefault(gruppe) + r.Anteil;
                if (!ersterEintrag.ContainsKey(gruppe)) ersterEintrag[gruppe] = r;
            }

            if (r.Oberrecht is { } orf && Get<RawRecht>(orf) is { } ober)
            {
                string oberBezug = (ober.Ort ?? ober.Region)?.Key ?? "";
                if (ober.Art != r.Art || oberBezug != bezug)
                    Err(r, "D054", orf.Path, $"oberrecht \"{orf.Key}\" hat andere art oder anderen Bezug (erwartet gleiche art und gleichen ort/region).");
                else if (r.Herr is { } herr && (ober.Inhaber is null || ober.Inhaber.Value.Key != herr.Key))
                    Err(r, "D054", orf.Path, $"inhaber des oberrechts \"{orf.Key}\" ist nicht der herr \"{herr.Key}\" dieses Rechts.");
            }
        }
        foreach (var (gruppe, summe) in summen)
            if (summe > 1000)
            {
                var r = ersterEintrag[gruppe];
                Err(r, "D053", r.Path, $"Summe der anteil-Werte für {r.Art} an \"{(r.Ort ?? r.Region)?.Key}\" ist {summe} Promille (höchstens 1000).");
            }

        foreach (var e in _s.All) CheckAnachronismen(e);
    }

    private void CheckElternteil(RawPerson kind, Ref? eltern, Geschlecht erwartet, string feld, string text)
    {
        if (eltern is not { } r || Get<RawPerson>(r) is not { } el) return;
        if (el.Geschlecht != erwartet)
            Err(kind, "D051", r.Path, $"{feld} \"{r.Key}\" ist nicht {text}.");
        if (el.Geboren.Wert >= kind.Geboren.Wert)
            Err(kind, "D052", r.Path, $"{feld} \"{r.Key}\" (geboren {el.Geboren.Wert}) ist nicht vor dem Kind geboren ({kind.Geboren.Wert}).");
    }

    /// <summary>Beziehungen, die nur in einer Richtung stehen müssen, in beide Richtungen auflösen (sortiert, ohne Doppelte).</summary>
    public static SortedDictionary<string, SortedSet<string>> Symmetrize<T>(IEnumerable<T> items, Func<T, IEnumerable<Ref>> refs) where T : RawEntry
    {
        var result = new SortedDictionary<string, SortedSet<string>>(StringComparer.Ordinal);
        foreach (var i in items) result[i.Key] = new SortedSet<string>(StringComparer.Ordinal);
        foreach (var i in items)
            foreach (var r in refs(i))
                if (result.ContainsKey(r.Key) && r.Key != i.Key) { result[i.Key].Add(r.Key); result[r.Key].Add(i.Key); }
        return result;
    }

    private void CheckAnachronismen(RawEntry e)
    {
        var texts = new List<(string Path, string? Text)> { (e.Path + ".name", e.Display), (e.Path + ".anmerkung", e.Herkunft.Anmerkung) };
        switch (e)
        {
            case RawOrt o: texts.Add((o.Path + ".beschreibung", o.Beschreibung)); texts.AddRange(o.Namensformen.Select((n, i) => ($"{o.Path}.namensformen[{i}].form", (string?)n.Form))); break;
            case RawHaus h: texts.Add((h.Path + ".beschreibung", h.Beschreibung)); break;
            case RawRegion r: texts.Add((r.Path + ".beschreibung", r.Beschreibung)); break;
            case RawRecht r: texts.Add((r.Path + ".bezeichnung", r.Bezeichnung)); texts.Add((r.Path + ".beschreibung", r.Beschreibung)); break;
            case RawPerson p: texts.Add((p.Path + ".beiname", p.Beiname)); break;
        }
        foreach (var (path, text) in texts)
        {
            if (text is null) continue;
            foreach (var wort in Anachronismen)
                if (text.Contains(wort, StringComparison.OrdinalIgnoreCase))
                    Warn(e, "W004", path, $"Möglicher Anachronismus: \"{wort}\" (siehe Skill historische-quellen).");
        }
    }
}
