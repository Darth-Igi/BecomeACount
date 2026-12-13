using System.Collections.Immutable;

namespace BecomeACount.Sim.Data;

/// <summary>Baut den Katalog: Int-Ids je Typ nach Schlüssel (ordinal) sortiert, ab 1 (ADR 0004, Abschnitt 7).</summary>
internal static class CatalogBuilder
{
    public static ContentCatalog Build(EntrySet s)
    {
        var regionen = Sorted(s.Regionen); var orte = Sorted(s.Orte); var haeuser = Sorted(s.Haeuser);
        var personen = Sorted(s.Personen); var rechte = Sorted(s.Rechte);

        var rid = KeyIds(regionen); var oid = KeyIds(orte); var hid = KeyIds(haeuser); var pid = KeyIds(personen); var cid = KeyIds(rechte);

        int R(Ref? r) => rid[r!.Value.Key];
        OrtId? O(Ref? r) => r is null ? null : new OrtId(oid[r.Value.Key]);
        HausId? H(Ref? r) => r is null ? null : new HausId(hid[r.Value.Key]);
        PersonId? P(Ref? r) => r is null ? null : new PersonId(pid[r.Value.Key]);
        Rechtstraeger? T(Ref? r) => r is null ? null
            : Data.Ids.PrefixOf(r.Value.Key) == "haus" ? new Rechtstraeger(RechtstraegerArt.Haus, hid[r.Value.Key])
            : new Rechtstraeger(RechtstraegerArt.Person, pid[r.Value.Key]);

        var nachbarn = Validator.Symmetrize(orte, o => o.Nachbarn);
        var ehen = Validator.Symmetrize(personen, p => p.Ehen);

        var rd = regionen.Select(e => new RegionDef(new RegionId(rid[e.Key]), e.Key, e.Display, e.Stichjahr, e.Sw, e.No, e.Beschreibung, e.Herkunft)).ToImmutableArray();
        var od = orte.Select(e => new OrtDef(new OrtId(oid[e.Key]), e.Key, e.Display, new RegionId(R(e.Region)), e.Typ, e.Lage, e.LageGen, e.Zustand,
            e.WuestSeit, e.HistWuestAb, e.Ersterwaehnung, e.Einwohner, e.Hufen, O(e.Pfarrei),
            nachbarn[e.Key].Select(k => new OrtId(oid[k])).ToImmutableArray(),
            e.Namensformen.ToImmutableArray(), e.Beschreibung, e.Herkunft)).ToImmutableArray();
        var hd = haeuser.Select(e => new HausDef(new HausId(hid[e.Key]), e.Key, e.Display, e.Typ, e.Stand, e.Region is null ? null : new RegionId(R(e.Region)),
            O(e.Stammsitz), P(e.Oberhaupt), H(e.Dienstherr), e.Beschreibung, e.Herkunft)).ToImmutableArray();
        var pd = personen.Select(e => new PersonDef(new PersonId(pid[e.Key]), e.Key, e.Vorname, e.Beiname, H(e.Haus), e.Geschlecht, e.Geboren, e.Gestorben,
            P(e.Vater), P(e.Mutter), ehen[e.Key].Select(k => new PersonId(pid[k])).ToImmutableArray(), e.Stellung, O(e.Residenz), e.Herkunft)).ToImmutableArray();
        var cd = rechte.Select(e => new RechtDef(new RechtId(cid[e.Key]), e.Key, e.Art, e.Bezeichnung, O(e.Ort), e.Region is null ? null : new RegionId(R(e.Region)),
            T(e.Inhaber)!.Value, e.Form, T(e.Herr), e.Oberrecht is null ? null : new RechtId(cid[e.Oberrecht.Value.Key]), e.Anteil, e.Seit, e.Pfand,
            e.Beschreibung, e.Herkunft)).ToImmutableArray();
        return new ContentCatalog(rd, od, hd, pd, cd);
    }

    private static List<T> Sorted<T>(List<T> l) where T : RawEntry => l.OrderBy(e => e.Key, StringComparer.Ordinal).ToList();

    private static Dictionary<string, int> KeyIds<T>(List<T> sorted) where T : RawEntry
    {
        var d = new Dictionary<string, int>(StringComparer.Ordinal);
        for (int i = 0; i < sorted.Count; i++) d[sorted[i].Key] = i + 1;
        return d;
    }
}

