using System.IO.Compression;
using System.Text;
using BecomeACount.Sim.Persistence;
using static BecomeACount.Sim.Tests.Persistence.SaveTestSupport;

namespace BecomeACount.Sim.Tests.Persistence;

/// <summary>
/// T13, Abnahme (QA): Lesen ist robust gegen manipulierte und abgeschnittene Dateien. Kein Aufruf von
/// <c>SaveFormat.Read</c> darf eine Ausnahme werfen; jeder Fehler wird zu einer Diagnose mit L-Code (ADR 0006, Abschnitt 7).
/// </summary>
public class SpielstandRobustheitTests
{
    private static void PruefeOhneAusnahme(byte[] bytes, ContentCatalogHolder h, string was)
    {
        SaveLoadResult r;
        try { r = Load(bytes, h.Catalog); }
        catch (Exception e) { throw new Xunit.Sdk.XunitException($"Unbehandelte Ausnahme bei {was}: {e.GetType().Name}: {e.Message}"); }
        if (r.Success) Assert.Empty(r.Diagnostics);
        else
        {
            Assert.Null(r.Simulation);
            var d = Assert.Single(r.Diagnostics);
            Assert.Matches("^L\\d{3}$", d.Code);
        }
    }

    private sealed record ContentCatalogHolder(BecomeACount.Sim.Data.ContentCatalog Catalog);

    [Fact]
    public void Abgeschnitten_JedeLaenge_KeineAusnahme()
    {
        var cat = Cat();
        var sim = Wetterau(cat);
        sim.StepDays(400);
        var h = new ContentCatalogHolder(cat);
        byte[] plain = Save(sim);
        for (int n = 0; n < plain.Length; n += Math.Max(1, plain.Length / 400))
            PruefeOhneAusnahme(plain[..n], h, $"JSON abgeschnitten bei {n}");
        byte[] gz = Save(sim, compress: true);
        for (int n = 0; n < gz.Length; n += Math.Max(1, gz.Length / 200))
            PruefeOhneAusnahme(gz[..n], h, $"gzip abgeschnitten bei {n}");
    }

    [Fact]
    public void ZufaelligeZeichenAenderungen_KeineAusnahme()
    {
        var cat = Cat();
        var sim = Wetterau(cat);
        sim.StepDays(400);
        sim.State.Households[0].ZinsPfennig = 5000;
        var h = new ContentCatalogHolder(cat);
        string json = Json(sim);
        var rnd = new Random(12345);   // nur im Test
        string[] ersatz = { "0", "9", "-1", "\"", "{", "}", "[", "]", ",", ":", "null", "true", "99999999999999999999", "1.5", "\"x\"", "" };
        int ok = 0, abgelehnt = 0;
        for (int i = 0; i < 3000; i++)
        {
            int pos = rnd.Next(json.Length);
            int len = rnd.Next(1, 4);
            string neu = json[..pos] + ersatz[rnd.Next(ersatz.Length)] + json[Math.Min(json.Length, pos + len)..];
            var bytes = Encoding.UTF8.GetBytes(neu);
            PruefeOhneAusnahme(bytes, h, $"Mutation {i} bei {pos}");
            if (Load(bytes, cat).Success) ok++; else abgelehnt++;
        }
        Assert.True(abgelehnt > 2000, $"Verdächtig wenige Ablehnungen: {abgelehnt} (ok {ok})");
    }

    [Fact]
    public void ZufaelligeByteAenderungen_Gzip_KeineAusnahme()
    {
        var cat = Cat();
        var sim = Wetterau(cat);
        sim.StepDays(100);
        var h = new ContentCatalogHolder(cat);
        byte[] gz = Save(sim, compress: true);
        var rnd = new Random(7);
        for (int i = 0; i < 1000; i++)
        {
            var b = (byte[])gz.Clone();
            b[rnd.Next(b.Length)] ^= (byte)(1 << rnd.Next(8));
            PruefeOhneAusnahme(b, h, $"Bitfehler {i}");
        }
    }

    [Fact]
    public void TiefVerschachtelt_UndDuplikatFelder_KeineAusnahme()
    {
        var h = new ContentCatalogHolder(Cat());
        PruefeOhneAusnahme(Encoding.UTF8.GetBytes(new string('[', 5000) + new string(']', 5000)), h, "tiefe Listen");
        PruefeOhneAusnahme(Encoding.UTF8.GetBytes("{\"format\":\"becomeacount-spielstand\",\"version\":1,\"a\":" + new string('[', 5000) + new string(']', 5000) + "}"), h, "tiefe Listen im Objekt");
        PruefeOhneAusnahme(Encoding.UTF8.GetBytes("{\"format\":\"becomeacount-spielstand\",\"version\":1,\"version\":1,\"kopf\":1}"), h, "Duplikate");
        PruefeOhneAusnahme(new byte[] { 0xEF, 0xBB, 0xBF, (byte)'{', 0xFF, 0xFE }, h, "ungültiges UTF-8");
        PruefeOhneAusnahme(new byte[] { 0x1F, 0x8B }, h, "nur gzip-Magic");
        PruefeOhneAusnahme(new byte[] { 0x1F }, h, "ein Byte");
    }

    [Fact]
    public void ReadHeader_ZufaelligeMutationen_NurSaveException()
    {
        var sim = Wetterau();
        string json = Json(sim);
        var rnd = new Random(99);
        for (int i = 0; i < 1000; i++)
        {
            int pos = rnd.Next(Math.Min(json.Length, 1200));
            string neu = json[..pos] + "\"" + json[Math.Min(json.Length, pos + rnd.Next(1, 3))..];
            try { using var ms = new MemoryStream(Encoding.UTF8.GetBytes(neu)); SaveFormat.ReadHeader(ms); }
            catch (SaveException) { }
            catch (Exception e) { throw new Xunit.Sdk.XunitException($"ReadHeader Mutation {i}: {e.GetType().Name}: {e.Message}"); }
        }
    }
}
