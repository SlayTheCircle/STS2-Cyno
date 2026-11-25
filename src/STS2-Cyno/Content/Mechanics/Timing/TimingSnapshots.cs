using System.Runtime.CompilerServices;

namespace CynoMod.Content.Mechanics;

internal static class TimingSnapshots
{
    private static readonly ConditionalWeakTable<CardPlay, TimingSnapshot> Snapshots = new();
    public static TimingSnapshot For(CardPlay play) => Snapshots.GetValue(play,
        p => new TimingSnapshot(CynoTiming.Current(p.GetPlayer()), CynoTiming.Empowered(p.GetPlayer())));
    public static bool Matches(CardPlay play, params int[] values)
    {
        var snapshot = For(play);
        return snapshot.Empowered || values.Contains(snapshot.Value);
    }
    public static bool Justice(CardPlay play, int threshold) => For(play).Empowered || For(play).Value >= threshold;
}

