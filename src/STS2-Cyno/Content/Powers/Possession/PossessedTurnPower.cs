namespace CynoMod.Content.Powers;

[RegisterPower]
public sealed class PossessedTurnPower : CynoPowerBase
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task BeforeHandDraw(Player player, PlayerChoiceContext context, ICombatState combat)
    {
        if (player != Owner.Player) return;
        await PowerCmd.Apply<PossessedStrengthPower>(context, Owner, 10, Owner, null);
        await PowerCmd.Apply<PossessedDexterityPower>(context, Owner, 10, Owner, null);
    }
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext context, Player player)
    {
        if (player != Owner.Player) return;
        await PlayerCmd.GainEnergy(1, player);
        await CardPileCmd.Draw(context, 2, player);
    }
    public override async Task AfterSideTurnEnd(PlayerChoiceContext context, CombatSide side, IEnumerable<Creature> participants)
    {
        if (!participants.Contains(Owner)) return;
        await PowerCmd.Remove(this);
        if (Owner.GetPower<TimingPower>() is { } timing)
        {
            timing.LockedThisTurn = false;
            await timing.Set(context, 1, reset: true);
        }
    }
}
