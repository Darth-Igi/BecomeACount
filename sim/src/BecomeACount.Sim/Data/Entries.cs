using System.Collections.Immutable;
using System.Text.Json;

namespace BecomeACount.Sim.Data;

/// <summary>Gemeinsame Felder gelesener Einträge (noch mit Text-Verweisen).</summary>
internal abstract class RawEntry
{
    public string File = "";
    public string Path = "";
    public string Key = "";
    public string Display = "";
    public Herkunft Herkunft = new(Quelle.Ergaenzt, ImmutableArray<Nachweis>.Empty, null);
    public List<Ref> Refs = new();
}

internal sealed class RawRegion : RawEntry
{
    public int Stichjahr; public GeoPunkt? Sw, No; public string? Beschreibung;
}
internal sealed class RawOrt : RawEntry
{
    public Ref? Region; public OrtTyp Typ; public GeoPunkt Lage; public GeoGenauigkeit LageGen; public SiedlungsZustand Zustand;
    public Jahresangabe? WuestSeit, HistWuestAb, Ersterwaehnung; public Spanne? Einwohner, Hufen; public Ref? Pfarrei;
    public List<Ref> Nachbarn = new(); public List<Namensform> Namensformen = new(); public string? Beschreibung;
}
internal sealed class RawHaus : RawEntry
{
    public HausTyp Typ; public Stand? Stand; public Ref? Region, Stammsitz, Oberhaupt, Dienstherr; public string? Beschreibung;
}
internal sealed class RawPerson : RawEntry
{
    public string Vorname = ""; public string? Beiname; public Ref? Haus; public Geschlecht Geschlecht;
    public Jahresangabe Geboren; public Jahresangabe? Gestorben; public Ref? Vater, Mutter, Residenz;
    public List<Ref> Ehen = new(); public Stellung? Stellung;
}
internal sealed class RawRecht : RawEntry
{
    public RechtArt Art; public string? Bezeichnung; public Ref? Ort, Region, Inhaber, Herr, Oberrecht; public Besitzform Form;
    public int Anteil = 1000; public Jahresangabe? Seit; public Betrag? Pfand; public string? Beschreibung;
}

/// <summary>Liest die Einträge der fünf Dateiarten (Phasen 2 und 3 nach ADR 0004).</summary>
internal static class EntryParser
{
    private static readonly string[] HausOderPerson = { "haus", "person" };

    private static T Begin<T>(Ctx c, Obj o, string file, string path, string prefix) where T : RawEntry, new()
    {
        var e = new T { File = file, Path = path };
        c.Refs = e.Refs;
        c.EntryId = null;
        var id = o.Str("id", true, 1, 64);
        if (id is not null)
        {
            if (!Ids.IsWellFormed(id)) c.Err("D013", o.P("id"), $"Id \"{id}\" verletzt das Muster (erwartet {prefix}-name in kebab-case: a-z, 0-9, Bindestrich, höchstens 64 Zeichen).");
            else if (Ids.PrefixOf(id) != prefix) c.Err("D013", o.P("id"), $"Id \"{id}\" passt nicht zur Dateiart: erwartet Präfix \"{prefix}-\".");
            else { e.Key = id; c.EntryId = id; }
        }
        e.Herkunft = Values.ParseHerkunft(c, o, Values.Stufe.Eintrag);
        return e;
    }

    private static Ref? Single(Obj o, string name, params string[] prefixes) => o.Reference(name, prefixes);

    public static RawRegion? Region(Ctx c, JsonElement el, string path)
    {
        var o = Obj.Of(c, el, path); if (o is null) return null;
        var e = Begin<RawRegion>(c, o, c.File, path, "region");
        e.Display = o.Str("name", true, 1, 120) ?? "";
        e.Stichjahr = o.Int("stichjahr", true, 1200, 1450) ?? 0;
        e.Beschreibung = o.Str("beschreibung", false);
        var ausd = o.Object("ausdehnung", false);
        if (ausd is not null)
        {
            e.Sw = Koord(c, ausd, "suedwest"); e.No = Koord(c, ausd, "nordost");
            ausd.Done();
            if (e.Sw is { } sw && e.No is { } no && (sw.BreiteMikrograd > no.BreiteMikrograd || sw.LaengeMikrograd > no.LaengeMikrograd))
                c.Err("D014", ausd.Path, "suedwest muss südlich und westlich von nordost liegen.");
        }
        o.Done();
        return e;
    }

    private static GeoPunkt? Koord(Ctx c, Obj parent, string name)
    {
        var o = parent.Object(name, true);
        return o is null ? null : Values.ParseKoordinaten(c, o)?.Punkt;
    }

    public static RawOrt? Ort(Ctx c, JsonElement el, string path)
    {
        var o = Obj.Of(c, el, path); if (o is null) return null;
        var e = Begin<RawOrt>(c, o, c.File, path, "ort");
        e.Display = o.Str("name", true, 1, 120) ?? "";
        var nf = o.List("namensformen", false);
        if (nf is not null)
            foreach (var (nel, npath) in nf)
            {
                var n = Obj.Of(c, nel, npath); if (n is null) continue;
                var form = n.Str("form", true, 1, 120);
                var jahr = Values.Jahr(c, n, "jahr");
                Values.Nachweise(c, n);
                n.Done();
                if (form is not null) e.Namensformen.Add(new Namensform(form, jahr));
            }
        e.Region = o.Reference("region", "region"); if (!o.Has("region")) c.Err("D010", o.Path, "Pflichtfeld \"region\" fehlt.");
        e.Typ = o.Enum("typ", Tables.OrtTyp, true) ?? default;
        var lage = o.Object("lage", true);
        if (lage is not null)
        {
            var k = lage.Object("koordinaten", true);
            if (k is not null && Values.ParseKoordinaten(c, k) is { } kg) { e.Lage = kg.Punkt; e.LageGen = kg.Genauigkeit; }
            lage.Str("beschreibung", false);
            lage.Str("gewaesser", false, 1, 120);
            lage.Done();
        }
        e.Ersterwaehnung = Values.Jahr(c, o, "ersterwaehnung");
        var s = o.Object("siedlung", true);
        if (s is not null)
        {
            e.Zustand = s.Enum("zustand", Tables.Zustand, true) ?? default;
            e.WuestSeit = Values.Jahr(c, s, "wuestSeit");
            e.HistWuestAb = Values.Jahr(c, s, "historischWuestAb");
            s.Str("anmerkung", false);
            s.Done();
        }
        e.Einwohner = Values.ParseSpanne(c, o, "einwohner");
        e.Hufen = Values.ParseSpanne(c, o, "hufen");
        e.Pfarrei = Single(o, "pfarrei", "ort");
        var nb = o.List("nachbarorte", false);
        if (nb is not null)
        {
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (var (nel, npath) in nb)
                if (Obj.RefOf(c, nel, npath, new[] { "ort" }) is { } r)
                    if (seen.Add(r.Key)) e.Nachbarn.Add(r);
                    else c.Err("D012", npath, $"Nachbarort \"{r.Key}\" doppelt aufgeführt.");
        }
        e.Beschreibung = o.Str("beschreibung", false);
        o.Done();
        return e;
    }

    public static RawHaus? Haus(Ctx c, JsonElement el, string path)
    {
        var o = Obj.Of(c, el, path); if (o is null) return null;
        var e = Begin<RawHaus>(c, o, c.File, path, "haus");
        e.Display = o.Str("name", true, 1, 120) ?? "";
        var typ = o.Enum("typ", Tables.HausTyp, true);
        e.Typ = typ ?? default;
        e.Stand = o.Enum("stand", Tables.Stand, false);
        if (typ == HausTyp.Geschlecht && !o.Has("stand")) c.Err("D010", o.Path, "Pflichtfeld \"stand\" fehlt (nötig bei typ \"geschlecht\").");
        if (typ is not null && typ != HausTyp.Geschlecht && o.Has("stand"))
            c.Err("D017", o.P("stand"), "stand ist nur bei typ \"geschlecht\" erlaubt.");
        e.Region = Single(o, "region", "region");
        e.Stammsitz = Single(o, "stammsitz", "ort");
        e.Oberhaupt = Single(o, "oberhaupt", "person");
        e.Dienstherr = Single(o, "dienstherr", "haus");
        e.Beschreibung = o.Str("beschreibung", false);
        o.Done();
        return e;
    }

    public static RawPerson? Person(Ctx c, JsonElement el, string path)
    {
        var o = Obj.Of(c, el, path); if (o is null) return null;
        var e = Begin<RawPerson>(c, o, c.File, path, "person");
        e.Vorname = o.Str("vorname", true, 1, 120) ?? "";
        e.Display = e.Vorname;
        e.Beiname = o.Str("beiname", false, 1, 120);
        e.Haus = Single(o, "haus", "haus");
        e.Geschlecht = o.Enum("geschlecht", Tables.Geschlecht, true) ?? default;
        if (!o.Has("geboren")) c.Err("D010", o.Path, "Pflichtfeld \"geboren\" fehlt.");
        e.Geboren = Values.Jahr(c, o, "geboren") ?? default;
        e.Gestorben = Values.Jahr(c, o, "gestorben");
        e.Vater = Single(o, "vater", "person");
        e.Mutter = Single(o, "mutter", "person");
        var ehen = o.List("ehen", false);
        if (ehen is not null)
            foreach (var (eel, epath) in ehen)
            {
                var eo = Obj.Of(c, eel, epath); if (eo is null) continue;
                if (!eo.Has("partner")) c.Err("D010", epath, "Pflichtfeld \"partner\" fehlt.");
                else if (eo.Reference("partner", "person") is { } p) e.Ehen.Add(p);
                Values.Jahr(c, eo, "seit");   // wird geprüft, aber nicht in den Katalog übernommen (Format v1)
                eo.Done();
            }
        e.Stellung = o.Enum("stellung", Tables.Stellung, false);
        e.Residenz = Single(o, "residenz", "ort");
        o.Done();
        return e;
    }

    public static RawRecht? Recht(Ctx c, JsonElement el, string path)
    {
        var o = Obj.Of(c, el, path); if (o is null) return null;
        var e = Begin<RawRecht>(c, o, c.File, path, "recht");
        e.Art = o.Enum("art", Tables.RechtArt, true) ?? default;
        e.Bezeichnung = o.Str("bezeichnung", false, 1, 120);
        e.Ort = Single(o, "ort", "ort");
        e.Region = Single(o, "region", "region");
        if (e.Ort is not null && e.Region is not null) c.Err("D017", o.Path, "ort und region zugleich sind nicht erlaubt: genau einen Bezug angeben.");
        else if (e.Ort is null && e.Region is null) c.Err("D010", o.Path, "Pflichtfeld fehlt: genau eins von \"ort\" oder \"region\".");
        if (!o.Has("inhaber")) c.Err("D010", o.Path, "Pflichtfeld \"inhaber\" fehlt.");
        e.Inhaber = Single(o, "inhaber", HausOderPerson);
        var form = o.Enum("form", Tables.Besitzform, true);
        e.Form = form ?? default;
        e.Herr = Single(o, "herr", HausOderPerson);
        e.Oberrecht = Single(o, "oberrecht", "recht");
        if (form == Besitzform.Eigen)
        {
            if (e.Herr is not null) c.Err("D017", o.P("herr"), "herr ist bei form \"eigen\" (Allod) nicht erlaubt.");
            if (e.Oberrecht is not null) c.Err("D017", o.P("oberrecht"), "oberrecht ist bei form \"eigen\" (Allod) nicht erlaubt.");
        }
        else if (form is not null && e.Herr is null && !o.Has("herr"))
            c.Err("D010", o.Path, $"Pflichtfeld \"herr\" fehlt (nötig bei form \"{Name(form.Value)}\").");
        e.Anteil = o.Int("anteil", false, 1, 1000) ?? 1000;
        e.Seit = Values.Jahr(c, o, "seit");
        e.Pfand = Values.ParseBetrag(c, o, "pfandsumme");
        if (form == Besitzform.Pfand && !o.Has("pfandsumme")) c.Err("D010", o.Path, "Pflichtfeld \"pfandsumme\" fehlt (nötig bei form \"pfand\").");
        if (form is not null && form != Besitzform.Pfand && o.Has("pfandsumme"))
            c.Err("D017", o.P("pfandsumme"), "pfandsumme ist nur bei form \"pfand\" erlaubt.");
        e.Beschreibung = o.Str("beschreibung", false);
        o.Done();
        return e;
    }

    private static string Name(Besitzform f) => f.ToString().ToLowerInvariant();
}
