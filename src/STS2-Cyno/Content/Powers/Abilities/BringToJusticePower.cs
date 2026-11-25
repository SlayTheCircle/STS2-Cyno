namespace CynoMod.Content.Powers;
[RegisterPower]
public sealed class BringToJusticePower : CynoPowerBase
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public int Possession { get; set; }
    public override async Task BeforeSideTurnEnd(PlayerChoiceContext context, CombatSide side, IEnumerable<Creature> participants)
    {
        if (!participants.Contains(Owner) || CynoTiming.Current(Owner.Player!) != 1) return;
        await CreatureCmd.GainBlock(Owner, Amount, ValueProp.Unpowered, null);
        await PowerCmd.Apply<PossessionPower>(context, Owner, Possession, Owner, null);
    }
}
