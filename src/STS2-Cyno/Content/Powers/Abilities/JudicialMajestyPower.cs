namespace CynoMod.Content.Powers;
[RegisterPower]
public sealed class JudicialMajestyPower : CynoPowerBase
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override async Task BeforeSideTurnEnd(PlayerChoiceContext context, CombatSide side, IEnumerable<Creature> participants)
    {
        if (participants.Contains(Owner)) await CreatureCmd.GainBlock(Owner, (Owner.GetPower<PossessionPower>()?.Amount ?? 0) * Amount, ValueProp.Unpowered, null);
    }
}
