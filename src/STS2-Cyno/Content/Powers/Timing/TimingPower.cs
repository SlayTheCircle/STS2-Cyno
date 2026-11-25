namespace CynoMod.Content.Powers;

/// <summary>Current timing, combat counters and turn-local restrictions.</summary>
[RegisterPower]
public sealed class TimingPower : CynoPowerBase
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public bool LockedThisTurn { get; set; }
    public bool FellThisTurn { get; private set; }
    public bool TimingTriggeredThisTurn { get; private set; }
    public int? LastTriggeredTiming { get; private set; }
    public int JusticeTriggers { get; private set; }
    public int JusticeTriggersThisTurn { get; private set; }

    public void RecordTiming(int value) { TimingTriggeredThisTurn = true; LastTriggeredTiming = value; }
    public void RecordJustice() { JusticeTriggers++; JusticeTriggersThisTurn++; }

    public async Task Set(PlayerChoiceContext context, int value, bool reset = false)
    {
        if (LockedThisTurn) return;
        int previous = Amount;
        int next = ((value - 1) % 4 + 4) % 4 + 1;
        if (next < previous) FellThisTurn = true;
        if (next != previous) await PowerCmd.ModifyAmount(context, this, next - previous, Owner, null);
        bool isReset = next == 1 && (reset || previous != next);
        if (previous == next && !isReset) return;
        foreach (var listener in Owner.Powers.OfType<ICynoTimingChangedListener>().ToArray())
            await listener.AfterTimingChanged(context, Owner.Player!, previous, next, isReset);
    }
    public override async Task AfterCardPlayed(PlayerChoiceContext context, CardPlay play)
    {
        if (play.GetPlayer()?.Creature != Owner || play.Card is CynoCardBase { IsJustice: true }) return;
        if (Owner.HasPower<UnbrokenConsistencyPower>() && play.Card is CynoCardBase { HasTimingOneText: true }) return;
        await Set(context, Amount + 1);
    }
    public override Task BeforeSideTurnStart(PlayerChoiceContext context, CombatSide side, IReadOnlyList<Creature> participants, ICombatState state)
    {
        if (participants.Contains(Owner)) { LockedThisTurn = false; FellThisTurn = false; TimingTriggeredThisTurn = false; JusticeTriggersThisTurn = 0; }
        return Task.CompletedTask;
    }
}
