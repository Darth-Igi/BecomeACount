using BecomeACount.Sim.Data;

namespace BecomeACount.Sim.Tests.Data;

/// <summary>Kleine, gültige Testdaten im Speicher und Hilfen, sie gezielt zu beschädigen.</summary>
internal static class TestData
{
    public const string Belegt = "\"quelle\":\"belegt\",\"nachweis\":[{\"art\":\"regest\",\"titel\":\"Hessisches Urkundenbuch\",\"fundstelle\":\"Nr. 12\"}]";
    public const string Ergaenzt = "\"quelle\":\"ergaenzt\",\"anmerkung\":\"plausibel nach Nachbardörfern\"";

    public const string AllgemeinHaeuser = "allgemein/haeuser.json";
    public const string Region = "regionen/wetterau/region.json";
    public const string Orte = "regionen/wetterau/orte.json";
    public const string Haeuser = "regionen/wetterau/haeuser.json";
    public const string Personen = "regionen/wetterau/personen.json";
    public const string Rechte = "regionen/wetterau/rechte.json";

    private static string Envelope(string art, string entries) =>
        "{ \"$schema\": \"../../schema/x.schema.json\", \"format\": 1, \"art\": \"" + art + "\", \"eintraege\": [" + entries + "] }";

    public static Dictionary<string, string> Valid() => new()
    {
        [AllgemeinHaeuser] = Envelope("haeuser", $$"""
            { "id": "haus-reich", "name": "Reich", "typ": "reich", {{Belegt}} },
            { "id": "haus-erzbistum-mainz", "name": "Erzbistum Mainz", "typ": "geistlich", {{Belegt}} }
            """),
        [Region] = Envelope("regionen", $$"""
            { "id": "region-wetterau", "name": "Wetterau", "stichjahr": 1250, {{Belegt}},
              "ausdehnung": { "suedwest": { "breite": 50.2, "laenge": 8.5 }, "nordost": { "breite": 50.6, "laenge": 9.1 } } }
            """),
        [Orte] = Envelope("orte", $$"""
            { "id": "ort-trais", "name": "Trais", "region": "region-wetterau", "typ": "dorf", {{Belegt}},
              "lage": { "koordinaten": { "breite": 50.451234, "laenge": 8.8144 } },
              "siedlung": { "zustand": "bewohnt" },
              "einwohner": { "min": 80, "max": 140, "quelle": "ergaenzt", "anmerkung": "Schätzung" },
              "nachbarorte": ["ort-gambach"] },
            { "id": "ort-gambach", "name": "Gambach", "region": "region-wetterau", "typ": "dorf", {{Belegt}},
              "lage": { "koordinaten": { "breite": 50.4, "laenge": 8.8 } },
              "siedlung": { "zustand": "bewohnt" }, "pfarrei": "ort-trais" }
            """),
        [Haeuser] = Envelope("haeuser", $$"""
            { "id": "haus-muenzenberg", "name": "Münzenberg", "typ": "geschlecht", "stand": "herr", "region": "region-wetterau",
              "stammsitz": "ort-trais", "oberhaupt": "person-ulrich-1", "dienstherr": "haus-reich", {{Belegt}} },
            { "id": "haus-falkenstein", "name": "Falkenstein", "typ": "geschlecht", "stand": "herr", "dienstherr": "haus-reich", {{Belegt}} }
            """),
        [Personen] = Envelope("personen", $$"""
            { "id": "person-ulrich-1", "vorname": "Ulrich", "haus": "haus-muenzenberg", "geschlecht": "m", "geboren": 1190,
              "ehen": [{ "partner": "person-adelheid" }], "stellung": "oberhaupt", "residenz": "ort-trais", {{Belegt}} },
            { "id": "person-adelheid", "vorname": "Adelheid", "haus": "haus-muenzenberg", "geschlecht": "w",
              "geboren": { "wert": 1195, "unsicher": true, "fruehestens": 1190, "spaetestens": 1200 }, {{Ergaenzt}} },
            { "id": "person-philipp", "vorname": "Philipp", "haus": "haus-muenzenberg", "geschlecht": "m", "geboren": 1225, "gestorben": 1270,
              "vater": "person-ulrich-1", "mutter": "person-adelheid", {{Ergaenzt}} },
            { "id": "person-konrad", "vorname": "Konrad", "haus": "haus-falkenstein", "geschlecht": "m", "geboren": 1200, {{Ergaenzt}} }
            """),
        [Rechte] = Envelope("rechte", $$"""
            { "id": "recht-grundherrschaft-trais-reich", "art": "grundherrschaft", "ort": "ort-trais", "inhaber": "haus-reich", "form": "eigen", {{Belegt}} },
            { "id": "recht-grundherrschaft-trais", "art": "grundherrschaft", "ort": "ort-trais", "inhaber": "haus-muenzenberg", "form": "lehen",
              "herr": "haus-reich", "oberrecht": "recht-grundherrschaft-trais-reich", "seit": 1230, {{Belegt}} },
            { "id": "recht-zehnt-trais-a", "art": "zehnt", "ort": "ort-trais", "inhaber": "haus-muenzenberg", "form": "eigen", "anteil": 500, {{Belegt}} },
            { "id": "recht-zehnt-trais-b", "art": "zehnt", "ort": "ort-trais", "inhaber": "haus-falkenstein", "form": "pfand", "herr": "haus-muenzenberg",
              "anteil": 500, "pfandsumme": { "wert": 300, "einheit": "mark-silber" }, {{Belegt}} },
            { "id": "recht-vogtei-wetterau", "art": "vogtei", "region": "region-wetterau", "inhaber": "person-ulrich-1", "form": "amt", "herr": "haus-reich", {{Belegt}} }
            """),
    };

    /// <summary>Ersetzt genau eine Stelle in einer Datei; schlägt fehl, wenn der Text nicht vorkommt (Testfehler, nicht Ladefehler).</summary>
    public static Dictionary<string, string> Mut(this Dictionary<string, string> files, string file, string old, string neu)
    {
        if (!files[file].Contains(old)) throw new InvalidOperationException($"'{old}' nicht in {file}");
        var copy = new Dictionary<string, string>(files) { [file] = files[file].Replace(old, neu) };
        return copy;
    }

    public static DataLoadResult Load(Dictionary<string, string> files, DataLoadOptions? o = null) =>
        ContentLoader.Load(new InMemoryDataSource(files), o);
}
