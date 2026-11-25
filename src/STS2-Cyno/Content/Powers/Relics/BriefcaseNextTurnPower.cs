namespace CynoMod.Content.Powers;

[RegisterPower]
public sealed class BriefcaseNextTurnPower : PowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override bool IsVisibleInternal => false;
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext context, Player player)
    {
        if (player != Owner.Player) return;
        await PowerCmd.Apply<BriefcaseDexterityPower>(context, Owner, Amount, Owner, null);
        await PowerCmd.Remove(this);
    }
}
