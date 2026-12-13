using BecomeACount.Sim.Core;

namespace BecomeACount.Sim.Data;

/// <summary>
/// Kanonische Prüfsumme des Katalogs: Typen in fester Reihenfolge, je Typ nach Id, Felder in fester Reihenfolge.
/// Nicht enthalten: beschreibung, anmerkung, nachweis, namensformen (Quellenkorrekturen ändern den Hash nicht).
/// </summary>
internal static class ContentHasher
{
    public static ulong Compute(ContentCatalog c)
    {
        var h = new StateHasher();
        h.Add((long)ContentLoader.FormatVersion);
        h.Add(c.Regionen.Length);
        foreach (var d in c.Regionen)
        {
            h.Add(d.Id.Value).Add(d.Key).Add(d.Name).Add(d.Stichjahr);
            Geo(h, d.Suedwest); Geo(h, d.Nordost);
        }
        h.Add(c.Orte.Length);
        foreach (var d in c.Orte)
        {
            h.Add(d.Id.Value).Add(d.Key).Add(d.Name).Add(d.Region.Value).Add((int)d.Typ);
            h.Add(d.Lage.BreiteMikrograd).Add(d.Lage.LaengeMikrograd).Add((int)d.LageGenauigkeit).Add((int)d.Zustand);
            Jahr(h, d.WuestSeit); Jahr(h, d.HistorischWuestAb); Jahr(h, d.Ersterwaehnung);
            Span(h, d.Einwohner); Span(h, d.Hufen);
            h.Add(d.Pfarrei?.Value ?? 0).Add(d.Nachbarorte.Length);
            foreach (var n in d.Nachbarorte) h.Add(n.Value);
        }
        h.Add(c.Haeuser.Length);
        foreach (var d in c.Haeuser)
        {
            h.Add(d.Id.Value).Add(d.Key).Add(d.Name).Add((int)d.Typ).Add((int?)d.Stand ?? 0).Add(d.Region?.Value ?? 0)
                .Add(d.Stammsitz?.Value ?? 0).Add(d.Oberhaupt?.Value ?? 0).Add(d.Dienstherr?.Value ?? 0);
        }
        h.Add(c.Personen.Length);
        foreach (var d in c.Personen)
        {
            h.Add(d.Id.Value).Add(d.Key).Add(d.Vorname).Add(d.Beiname ?? "").Add(d.Haus?.Value ?? 0).Add((int)d.Geschlecht);
            Jahr(h, d.Geboren); Jahr(h, d.Gestorben);
            h.Add(d.Vater?.Value ?? 0).Add(d.Mutter?.Value ?? 0).Add(d.Ehepartner.Length);
            foreach (var p in d.Ehepartner) h.Add(p.Value);
            h.Add((int?)d.Stellung ?? 0).Add(d.Residenz?.Value ?? 0);
        }
        h.Add(c.Rechte.Length);
        foreach (var d in c.Rechte)
        {
            h.Add(d.Id.Value).Add(d.Key).Add((int)d.Art).Add(d.Bezeichnung ?? "").Add(d.Ort?.Value ?? 0).Add(d.Region?.Value ?? 0);
            Traeger(h, d.Inhaber); Traeger(h, d.Herr);
            h.Add((int)d.Form).Add(d.Oberrecht?.Value ?? 0).Add(d.AnteilPromille);
            Jahr(h, d.Seit);
            h.Add(d.Pfandsumme is null ? 0 : 1).Add(d.Pfandsumme?.Wert ?? 0).Add((int?)d.Pfandsumme?.Einheit ?? 0);
        }
        return h.Value;
    }

    private static void Geo(StateHasher h, GeoPunkt? p) => h.Add(p is null ? 0 : 1).Add(p?.BreiteMikrograd ?? 0).Add(p?.LaengeMikrograd ?? 0);
    private static void Span(StateHasher h, Spanne? s) => h.Add(s is null ? 0 : 1).Add(s?.Min ?? 0).Add(s?.Max ?? 0).Add((int?)s?.Quelle ?? 0);
    private static void Traeger(StateHasher h, Rechtstraeger? t) => h.Add((int?)t?.Art ?? 0).Add(t?.Value ?? 0);
    private static void Jahr(StateHasher h, Jahresangabe? j)
    {
        h.Add(j is null ? 0 : 1);
        if (j is { } v) h.Add(v.Wert).Add(v.Unsicher ? 1 : 0).Add(v.Fruehestens ?? -1).Add(v.Spaetestens ?? -1);
    }
}
