using System.Reflection;
using BecomeACount.Sim.Data;
using BecomeACount.Sim.World;
using static BecomeACount.Sim.Tests.Data.TestData;

namespace BecomeACount.Sim.Tests.Data;

/// <summary>T12 (QA): Abdeckung des Hashes per Reflexion und Kantenfälle des Startjahrs.</summary>
public class StartStateQaTests
{
    private static SimState Basis() =>
        StartStateBuilder.Build(ContentLoader.LoadOrThrow(new InMemoryDataSource(Valid())), new StartOptions(42, 1250, "ort-trais")).State!;

    private static object? Andere(Type t, object? alt)
    {
        var u = Nullable.GetUnderlyingType(t);
        if (u is not null) return Andere(u, alt ?? Activator.CreateInstance(u));
        if (t == typeof(int)) return (int)alt! + 1;
        if (t == typeof(long)) return (long)alt! + 1;
        if (t == typeof(ulong)) return (ulong)alt! + 1;
        if (t == typeof(bool)) return !(bool)alt!;
        if (t.IsEnum)
        {
            var vals = Enum.GetValues(t).Cast<object>().ToList();
            return vals.First(v => !v.Equals(alt));
        }
        if (t.IsValueType && t != typeof(Rechtstraeger) && t.GetProperty("Value") is { } pv && pv.PropertyType == typeof(int))
            return Activator.CreateInstance(t, (int)pv.GetValue(alt)! + 7);
        if (t == typeof(Rechtstraeger)) return new Rechtstraeger(RechtstraegerArt.Haus, ((Rechtstraeger)alt!).Value + 1);
        return null;
    }

    private static IEnumerable<(object Ziel, PropertyInfo P)> Eigenschaften(SimState s)
    {
        foreach (var p in typeof(SimState).GetProperties())
            if (p.Name is "Seed" or "Startjahr" or "Heimatort" or "NextOrtId" or "NextHausId" or "NextPersonId" or "NextRechtId" or "ContentHash")
                yield return (s, p);
        foreach (var o in new object[] { s.Orte[0], s.Haeuser[0], s.Personen[2], s.Rechte[0] })
            foreach (var p in o.GetType().GetProperties().Where(p => p.SetMethod is not null))
                yield return (o, p);
    }

    [Fact]
    public void Hash_ReagiertAufJedeEigenschaftDerZustandsobjekte_PerReflexion()
    {
        ulong basis = Basis().ComputeHash();
        var s0 = Basis();
        int geprueft = 0;
        var namen = Eigenschaften(s0).Select(x => x.Ziel.GetType().Name + "." + x.P.Name).ToList();
        for (int i = 0; i < namen.Count; i++)
        {
            var s = Basis();
            var (ziel, p) = Eigenschaften(s).ElementAt(i);
            var alt = p.GetValue(ziel);
            var neu = Andere(p.PropertyType, alt);
            Assert.True(neu is not null || p.PropertyType.IsGenericType, $"Kein Testwert für {namen[i]}");
            if (neu is null) { Assert.IsType<List<PersonId>>(alt); ((List<PersonId>)alt!).Add(new PersonId(1)); }
            else p.SetValue(ziel, neu);
            Assert.True(basis != s.ComputeHash(), $"Hash ignoriert {namen[i]}");
            geprueft++;
        }
        Assert.True(geprueft > 30, "Zu wenige Eigenschaften geprüft: " + geprueft);
    }

    [Fact]
    public void Tod_ImStartjahr_GiltAlsTot()
    {
        var files = Valid().Mut(Personen, "\"geboren\": 1190,", "\"geboren\": 1190, \"gestorben\": 1250,");
        var r = StartStateBuilder.Build(ContentLoader.LoadOrThrow(new InMemoryDataSource(files)), new StartOptions(1, 1250, "ort-trais"));
        Assert.False(r.Success);
        Assert.Contains(r.Diagnostics, d => d.Code == "S002" && d.Message.Contains("schon tot"));
    }

    [Fact]
    public void Tod_NachDemStartjahr_IstErlaubt_PersonLebt_KeinTodesjahrImZustand()
    {
        var files = Valid().Mut(Personen, "\"geboren\": 1190,", "\"geboren\": 1190, \"gestorben\": 1251,");
        var r = StartStateBuilder.Build(ContentLoader.LoadOrThrow(new InMemoryDataSource(files)), new StartOptions(1, 1250, "ort-trais"));
        Assert.True(r.Success, string.Join("\n", r.Diagnostics));
        Assert.DoesNotContain(r.State!.Personen, p => p.Gestorben != 0);
        Assert.DoesNotContain(r.State.Personen, p => p.Lebensstand == Lebensstand.Tot);
    }

    [Fact]
    public void GeburtNachStartjahr_NichtOberhaupt_IstErlaubt_UndLebtNochNicht()
    {
        var files = Valid().Mut(Personen, "\"geboren\": 1225", "\"geboren\": 1260");
        var r = StartStateBuilder.Build(ContentLoader.LoadOrThrow(new InMemoryDataSource(files)), new StartOptions(1, 1250, "ort-trais"));
        Assert.True(r.Success, string.Join("\n", r.Diagnostics));
        var p = r.State!.Personen.Single(x => x.Geboren == 1260);
        Assert.Equal(Lebensstand.Ungeboren, p.Lebensstand);
        Assert.Equal(0, p.Gestorben);
    }

    [Fact]
    public void Ids_SindLueckenlos_IndexIstIdMinusEins_Und_ZaehlerHinterHoechsterId()
    {
        var s = Basis();
        for (int i = 0; i < s.Personen.Count; i++) Assert.Equal(i + 1, s.Personen[i].Id.Value);
        for (int i = 0; i < s.Rechte.Count; i++) Assert.Equal(i + 1, s.Rechte[i].Id.Value);
        for (int i = 0; i < s.Haeuser.Count; i++) Assert.Equal(i + 1, s.Haeuser[i].Id.Value);
        Assert.Equal(s.Personen.Max(p => p.Id.Value) + 1, s.NextPersonId);
        Assert.Equal(s.Rechte.Max(p => p.Id.Value) + 1, s.NextRechtId);
    }

    [Fact]
    public void Start_ZaehltHellerGanzzahligUndLiestKeineGleitkommaWerte()
    {
        Assert.Equal(0, StartWerte.InPfennig(new Betrag(1, Geldeinheit.Heller)));
        Assert.Equal(long.MaxValue / 240 * 240, StartWerte.InPfennig(new Betrag(long.MaxValue / 240, Geldeinheit.Pfund)));
    }
}
