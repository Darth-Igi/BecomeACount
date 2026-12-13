using BecomeACount.Sim.Persistence;

namespace BecomeACount.Sim.Commands;

/// <summary>
/// Registrierung der Befehlstypen mit stabilem Typschlüssel und Schreib-/Lesecode (ADR 0006, Abschnitt 4).
/// Keine Reflexion. Ein Typschlüssel wird nie umbenannt; Änderungen an Befehlsfeldern sind Formatänderungen.
/// </summary>
public static class CommandCodec
{
    private sealed record Entry(string Key, Type Type, Action<IStateWriter, ICommand> Write, Func<IStateReader, long, int, ICommand> Read);

    private static readonly Entry[] Entries =
    {
        new("verkaufe-getreide", typeof(VerkaufeGetreide),
            (w, c) =>
            {
                var v = (VerkaufeGetreide)c;
                w.Ref("haushalt", RefKind.Haushalt, v.HouseholdId);
                w.Int("scheffel", v.Scheffel);
                w.Int("pfennigJeScheffel", v.PfennigJeScheffel);
            },
            (r, tick, sequence) => new VerkaufeGetreide(tick, sequence, r.Ref("haushalt", RefKind.Haushalt), r.Int("scheffel"), r.Int("pfennigJeScheffel"))),
    };

    /// <summary>Typschlüssel eines Befehls; wirft, wenn der Typ nicht registriert ist.</summary>
    public static string KeyOf(ICommand command) => Find(command).Key;

    private static Entry Find(ICommand command)
    {
        var type = command.GetType();
        foreach (var e in Entries)
            if (e.Type == type) return e;
        throw new InvalidOperationException($"Befehlstyp {type.Name} ist nicht im CommandCodec registriert und nicht speicherbar.");
    }

    /// <summary>Schreibt Typ, Tick, Sequenz und die Parameter des Befehls in das geöffnete Objekt.</summary>
    public static void Write(IStateWriter w, ICommand command)
    {
        var e = Find(command);
        w.String("typ", e.Key);
        w.Int("tick", command.ExecuteAtTick);
        w.Int("sequenz", command.Sequence);
        e.Write(w, command);
    }

    /// <summary>Liest einen Befehl; ein unbekannter Typschlüssel ist L030.</summary>
    public static ICommand Read(IStateReader r)
    {
        string key = r.String("typ");
        long tick = r.Int("tick");
        int sequence = r.Int32("sequenz");
        foreach (var e in Entries)
            if (string.Equals(e.Key, key, StringComparison.Ordinal)) return e.Read(r, tick, sequence);
        throw new SaveException("L030", "typ", $"Unbekannter Befehlstyp \"{key}\".");
    }
}
