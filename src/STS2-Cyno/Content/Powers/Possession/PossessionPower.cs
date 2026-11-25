namespace CynoMod.Content.Powers;

[RegisterPower]
public sealed class PossessionPower : CynoPowerBase
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override bool ShouldTakeExtraTurn(Player player) => player == Owner.Player && Amount >= 8;
    public override async Task AfterTakingExtraTurn(Player player)
    {
        if (player != Owner.Player || Amount < 8) return;
        PlayerChoiceContext context = new ThrowingPlayerChoiceContext();
        await PowerCmd.Apply<PossessedTurnPower>(context, Owner, 1, Owner, null);
        await PowerCmd.ModifyAmount(context, this, -8, Owner, null);
    }
}
