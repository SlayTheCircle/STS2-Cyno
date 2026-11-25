namespace CynoMod.Content.Powers;
[RegisterPower]
public sealed class ProperPunishmentPower : CynoPowerBase
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override async Task BeforeSideTurnEnd(PlayerChoiceContext context, CombatSide side, IEnumerable<Creature> participants)
    {
        if (!participants.Contains(Owner)) return;
        int amount = CynoTiming.Current(Owner.Player!) * Amount;
        await CreatureCmd.Heal(Owner, amount);
        await CynoBlockCommands.Lose(context, Owner, amount, Owner);
    }
}
