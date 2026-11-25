namespace CynoMod.Content.Powers;
[RegisterPower]
public sealed class ImpartialJusticePower : CynoPowerBase
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override async Task BeforeSideTurnEnd(PlayerChoiceContext context, CombatSide side, IEnumerable<Creature> participants)
    {
        if (!participants.Contains(Owner) || Owner.GetPower<TimingPower>() is not { FellThisTurn: false } timing) return;
        await CreatureCmd.GainBlock(Owner, Amount, ValueProp.Unpowered, null);
        await timing.Set(context, 1, reset: true);
    }
}
