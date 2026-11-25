namespace CynoMod.Content.Mechanics;

/// <summary>Executes actual conditional effects and notifies listeners once per activation.</summary>
public static class CynoEffects
{
    public static async Task<bool> Timing(PlayerChoiceContext context, CardPlay play, int value, Func<Task> effect)
        => await Timing(context, play, new[] { value }, effect);
    public static async Task<bool> Timing(PlayerChoiceContext context, CardPlay play, int[] values, Func<Task> effect)
    {
        if (!TimingSnapshots.Matches(play, values)) return false;
        var player = play.GetPlayer();
        int repeats = 1;
        if (player.Creature.GetPower<RepeatTimingPower>() is { } repeat)
        {
            repeats++;
            await PowerCmd.Decrement(repeat);
        }
        for (int i = 0; i < repeats; i++)
        {
            var timing = player.Creature.GetPower<TimingPower>();
            bool first = timing?.TimingTriggeredThisTurn != true;
            int? previous = timing?.LastTriggeredTiming;
            if (timing is not null) timing.RecordTiming(TimingSnapshots.For(play).Value);
            await effect();
            foreach (var listener in player.Creature.Powers.OfType<ICynoTimingEffectListener>().ToArray())
                await listener.AfterTimingEffect(context, play, TimingSnapshots.For(play).Value, previous, first);
        }
        return true;
    }
    public static async Task<bool> Justice(PlayerChoiceContext context, CardPlay play, int threshold, Func<Task> effect)
    {
        if (!TimingSnapshots.Justice(play, threshold)) return false;
        var player = play.GetPlayer();
        player.Creature.GetPower<TimingPower>()?.RecordJustice();
        await effect();
        foreach (var listener in player.Creature.Powers.OfType<ICynoJusticeListener>().ToArray())
            await listener.AfterJusticeEffect(context, play);
        return true;
    }
}
