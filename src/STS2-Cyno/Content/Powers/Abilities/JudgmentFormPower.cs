namespace CynoMod.Content.Powers;
[RegisterPower]
public sealed class JudgmentFormPower : CynoPowerBase
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override async Task BeforeSideTurnEnd(PlayerChoiceContext context, CombatSide side, IEnumerable<Creature> participants)
    {
        if (!participants.Contains(Owner)) return;
        int total = Owner.Player!.PlayerCombatState!.Hand.Cards.Sum(c => Math.Max(0, c.EnergyCost.GetWithModifiers(CostModifiers.All)));
        int gain = total / 3 * Amount;
        if (gain > 0) await PowerCmd.Apply<PossessionPower>(context, Owner, gain, Owner, null);
    }
}
