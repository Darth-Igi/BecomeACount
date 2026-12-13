using System.Collections.Immutable;
using System.Text.Json;

namespace BecomeACount.Sim.Data;

/// <summary>Zuordnungstabellen JSON-Wert zu Enum (ADR 0004: kein Enum.Parse).</summary>
internal static class Tables
{
    public static readonly EnumTable<Quelle> Quelle = new(("belegt", Data.Quelle.Belegt), ("ergaenzt", Data.Quelle.Ergaenzt));
    public static readonly EnumTable<NachweisArt> NachweisArt = new(("edition", Data.NachweisArt.Edition), ("regest", Data.NachweisArt.Regest),
        ("fachliteratur", Data.NachweisArt.Fachliteratur), ("lexikon", Data.NachweisArt.Lexikon), ("ueberblick", Data.NachweisArt.Ueberblick),
        ("wikipedia", Data.NachweisArt.Wikipedia));
    public static readonly EnumTable<OrtTyp> OrtTyp = new(("dorf", Data.OrtTyp.Dorf), ("weiler", Data.OrtTyp.Weiler), ("hof", Data.OrtTyp.Hof),
        ("muehle", Data.OrtTyp.Muehle), ("burg", Data.OrtTyp.Burg), ("stadt", Data.OrtTyp.Stadt), ("markt", Data.OrtTyp.Markt),
        ("kloster", Data.OrtTyp.Kloster), ("stift", Data.OrtTyp.Stift));
    public static readonly EnumTable<SiedlungsZustand> Zustand = new(("bewohnt", SiedlungsZustand.Bewohnt), ("teilwuest", SiedlungsZustand.Teilwuest),
        ("wuest", SiedlungsZustand.Wuest));
    public static readonly EnumTable<GeoGenauigkeit> Genauigkeit = new(("ort", GeoGenauigkeit.Ort), ("ungefaehr", GeoGenauigkeit.Ungefaehr));
    public static readonly EnumTable<HausTyp> HausTyp = new(("geschlecht", Data.HausTyp.Geschlecht), ("geistlich", Data.HausTyp.Geistlich),
        ("reich", Data.HausTyp.Reich), ("stadt", Data.HausTyp.Stadt));
    public static readonly EnumTable<Stand> Stand = new(("bauer", Data.Stand.Bauer), ("meier", Data.Stand.Meier), ("dienstmann", Data.Stand.Dienstmann),
        ("ritter", Data.Stand.Ritter), ("burgmann", Data.Stand.Burgmann), ("amtmann", Data.Stand.Amtmann), ("herr", Data.Stand.Herr),
        ("erbhofamt", Data.Stand.Erbhofamt), ("graf", Data.Stand.Graf), ("fuerst", Data.Stand.Fuerst));
    public static readonly EnumTable<Geschlecht> Geschlecht = new(("m", Data.Geschlecht.Maennlich), ("w", Data.Geschlecht.Weiblich));
    public static readonly EnumTable<Stellung> Stellung = new(("oberhaupt", Data.Stellung.Oberhaupt), ("familie", Data.Stellung.Familie),
        ("geistlicher", Data.Stellung.Geistlicher), ("dienstmann", Data.Stellung.Dienstmann), ("ritter", Data.Stellung.Ritter),
        ("burgmann", Data.Stellung.Burgmann), ("amtmann", Data.Stellung.Amtmann), ("vogt", Data.Stellung.Vogt),
        ("schultheiss", Data.Stellung.Schultheiss), ("meier", Data.Stellung.Meier), ("schoeffe", Data.Stellung.Schoeffe),
        ("bauer", Data.Stellung.Bauer), ("handwerker", Data.Stellung.Handwerker));
    public static readonly EnumTable<RechtArt> RechtArt = new(("grundherrschaft", Data.RechtArt.Grundherrschaft), ("niedergericht", Data.RechtArt.Niedergericht),
        ("hochgericht", Data.RechtArt.Hochgericht), ("vogtei", Data.RechtArt.Vogtei), ("zehnt", Data.RechtArt.Zehnt),
        ("muehlenbann", Data.RechtArt.Muehlenbann), ("marktrecht", Data.RechtArt.Marktrecht), ("zoll", Data.RechtArt.Zoll),
        ("geleit", Data.RechtArt.Geleit), ("wildbann", Data.RechtArt.Wildbann), ("forst", Data.RechtArt.Forst),
        ("fischerei", Data.RechtArt.Fischerei), ("patronat", Data.RechtArt.Patronat), ("burglehen", Data.RechtArt.Burglehen),
        ("burg", Data.RechtArt.Burg), ("landvogtei", Data.RechtArt.Landvogtei), ("hofamt", Data.RechtArt.Hofamt));
    public static readonly EnumTable<Besitzform> Besitzform = new(("eigen", Data.Besitzform.Eigen), ("lehen", Data.Besitzform.Lehen),
        ("pfand", Data.Besitzform.Pfand), ("pacht", Data.Besitzform.Pacht), ("amt", Data.Besitzform.Amt));
    public static readonly EnumTable<Geldeinheit> Geldeinheit = new(("pfennig", Data.Geldeinheit.Pfennig), ("heller", Data.Geldeinheit.Heller),
        ("schilling", Data.Geldeinheit.Schilling), ("pfund", Data.Geldeinheit.Pfund), ("mark-silber", Data.Geldeinheit.MarkSilber));
}

/// <summary>Parser für wiederkehrende Teilstrukturen. Fehler werden gemeldet, der Rückgabewert ist dann null.</summary>
internal static class Values
{
    public const int JahrMin = 500, JahrMax = 1600;
    public const int MaxDecimals = 6;

    public enum Stufe { Eintrag, Spanne, Jahr }

    public static ImmutableArray<Nachweis> Nachweise(Ctx c, Obj o)
    {
        var items = o.List("nachweis", false);
        var b = ImmutableArray.CreateBuilder<Nachweis>();
        if (items is null) return b.ToImmutable();
        foreach (var (el, path) in items)
        {
            var n = Obj.Of(c, el, path);
            if (n is null) continue;
            var art = n.Enum("art", Tables.NachweisArt, true);
            var titel = n.Str("titel", true);
            var autor = n.Str("autor", false, 1, 120);
            int? jahr = n.Int("erscheinungsjahr", false, 1500, 2100);
            var fund = n.Str("fundstelle", false, 1, 120);
            var url = n.Str("url", false, 1, 500);
            if (url is not null && !(url.StartsWith("http://", StringComparison.Ordinal) || url.StartsWith("https://", StringComparison.Ordinal)))
                c.Err("D012", n.P("url"), $"URL muss mit http:// oder https:// beginnen, gefunden: \"{url}\".");
            n.Done();
            if (art is null || titel is null) continue;
            if (url is null && fund is null)
                c.Warn("W002", path, "Nachweis ohne url und ohne fundstelle ist schwer nachprüfbar.");
            b.Add(new Nachweis(art.Value, titel, autor, jahr, fund, url));
        }
        return b.ToImmutable();
    }

    /// <summary>Liest quelle, nachweis und anmerkung aus dem Objekt und prüft die Herkunftsregeln (D020 bis D023).</summary>
    public static Herkunft ParseHerkunft(Ctx c, Obj o, Stufe stufe)
    {
        var quelle = o.Has("quelle") ? o.Enum("quelle", Tables.Quelle, true) : null;
        if (!o.Has("quelle")) c.Err("D020", o.Path, "quelle fehlt. Erlaubt: \"belegt\" oder \"ergaenzt\".");
        else if (quelle is null) c.Err("D020", o.P("quelle"), "quelle ungültig. Erlaubt: \"belegt\" oder \"ergaenzt\".");
        var nachweise = Nachweise(c, o);
        var anm = o.Str("anmerkung", false);
        if (quelle == Quelle.Belegt && stufe != Stufe.Jahr)
        {
            if (nachweise.IsEmpty)
                c.Err("D021", o.Path, "quelle ist \"belegt\", aber nachweis fehlt. Nachweis ergänzen oder quelle auf \"ergaenzt\" mit anmerkung setzen.");
            else if (nachweise.All(n => n.Art == NachweisArt.Wikipedia))
                c.Err("D023", o.P("nachweis"), "quelle ist \"belegt\", aber alle Nachweise sind Wikipedia. Wikipedia ist nur Einstieg; Edition, Regest oder Fachliteratur nennen.");
        }
        else if (quelle == Quelle.Ergaenzt && anm is null)
        {
            if (stufe == Stufe.Eintrag) c.Err("D022", o.Path, "quelle ist \"ergaenzt\", aber anmerkung fehlt. Begründen, warum die Angabe plausibel ist.");
            else if (stufe == Stufe.Spanne) c.Warn("W001", o.Path, "Schätzwert mit quelle \"ergaenzt\" ohne anmerkung. Begründung ergänzen.");
        }
        return new Herkunft(quelle ?? Quelle.Ergaenzt, nachweise, anm);
    }

    public static Jahresangabe? Jahr(Ctx c, Obj parent, string name)
    {
        var raw = parent.Raw(name, false);
        return raw is null ? null : JahrOf(c, raw.Value, parent.P(name));
    }

    public static Jahresangabe? JahrOf(Ctx c, JsonElement v, string path)
    {
        if (v.ValueKind == JsonValueKind.Number)
        {
            int? w = Obj.IntOf(c, v, path, JahrMin, JahrMax);
            return w is null ? null : new Jahresangabe(w.Value, false, null, null);
        }
        var o = Obj.Of(c, v, path);
        if (o is null) return null;
        int? wert = o.Int("wert", true, JahrMin, JahrMax);
        bool unsicher = o.Bool("unsicher") ?? false;
        int? frueh = o.Int("fruehestens", false, JahrMin, JahrMax);
        int? spaet = o.Int("spaetestens", false, JahrMin, JahrMax);
        if (o.Has("quelle")) o.Enum("quelle", Tables.Quelle, false);
        Nachweise(c, o);
        o.Str("anmerkung", false);
        o.Done();
        if (wert is null) return null;
        if (frueh > wert) c.Err("D014", path, $"fruehestens ({frueh}) liegt nach wert ({wert}).");
        if (spaet < wert) c.Err("D014", path, $"spaetestens ({spaet}) liegt vor wert ({wert}).");
        return new Jahresangabe(wert.Value, unsicher, frueh, spaet);
    }

    public static Spanne? ParseSpanne(Ctx c, Obj parent, string name)
    {
        var o = parent.Object(name, false);
        if (o is null) return null;
        int? min = o.Int("min", true, 0, int.MaxValue);
        int? max = o.Int("max", true, 0, int.MaxValue);
        var h = ParseHerkunft(c, o, Stufe.Spanne);
        o.Done();
        if (min is null || max is null) return null;
        if (min > max) { c.Err("D014", o.Path, $"min ({min}) ist größer als max ({max})."); return null; }
        return new Spanne(min.Value, max.Value, h.Quelle);
    }

    public static Betrag? ParseBetrag(Ctx c, Obj parent, string name)
    {
        var o = parent.Object(name, false);
        if (o is null) return null;
        int? wert = o.Int("wert", true, 0, int.MaxValue);
        var einheit = o.Enum("einheit", Tables.Geldeinheit, true);
        o.Done();
        return wert is null || einheit is null ? null : new Betrag(wert.Value, einheit.Value);
    }

    public static (GeoPunkt Punkt, GeoGenauigkeit Genauigkeit)? ParseKoordinaten(Ctx c, Obj o)
    {
        int? breite = Mikrograd(c, o, "breite", 35, 60);
        int? laenge = Mikrograd(c, o, "laenge", -5, 25);
        var gen = o.Enum("genauigkeit", Tables.Genauigkeit, false);
        o.Done();
        if (breite is null || laenge is null) return null;
        return (new GeoPunkt(breite.Value, laenge.Value), gen ?? GeoGenauigkeit.Ort);
    }

    /// <summary>Liest eine Dezimalzahl als Text (nie als double) und wandelt sie ziffernweise in Mikrograd.</summary>
    private static int? Mikrograd(Ctx c, Obj o, string name, int minGrad, int maxGrad)
    {
        var raw = o.Raw(name, true);
        if (raw is null) return null;
        string path = o.P(name);
        if (raw.Value.ValueKind != JsonValueKind.Number)
        {
            c.Err("D012", path, $"Zahl erwartet, gefunden: {Obj.Describe(raw.Value)}.");
            return null;
        }
        string text = raw.Value.GetRawText();
        if (text.Contains('e') || text.Contains('E'))
        {
            c.Err("D015", path, $"Koordinate \"{text}\" in Exponentenschreibweise. Dezimalschreibweise mit höchstens {MaxDecimals} Nachkommastellen verwenden.");
            return null;
        }
        bool neg = text.StartsWith('-');
        string digits = neg ? text[1..] : text;
        int dot = digits.IndexOf('.');
        string ip = dot < 0 ? digits : digits[..dot];
        string fp = dot < 0 ? "" : digits[(dot + 1)..];
        if (fp.Length > MaxDecimals)
        {
            c.Err("D015", path, $"Koordinate \"{text}\" hat {fp.Length} Nachkommastellen, erlaubt sind höchstens {MaxDecimals}.");
            return null;
        }
        if (ip.Length is 0 or > 3) { c.Err("D012", path, $"Koordinate \"{text}\" ungültig."); return null; }
        int whole = 0;
        foreach (char ch in ip) whole = whole * 10 + (ch - '0');
        int frac = 0;
        foreach (char ch in fp.PadRight(MaxDecimals, '0')) frac = frac * 10 + (ch - '0');
        long micro = whole * 1_000_000L + frac;
        if (neg) micro = -micro;
        if (micro < minGrad * 1_000_000L || micro > maxGrad * 1_000_000L)
        {
            c.Err("D012", path, $"Koordinate {text} außerhalb des erlaubten Bereichs {minGrad} bis {maxGrad} Grad.");
            return null;
        }
        return (int)micro;
    }
}
