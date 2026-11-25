namespace CynoMod.Content.Powers;
[RegisterPower]
public sealed class DesertTrailsPower : CynoPowerBase
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext context, Player player)
    {
        if (player.Creature != Owner || Owner.GetPower<PossessionPower>() is not { } possession) return;
        int count = Math.Min(Amount, possession.Amount);
        await PowerCmd.ModifyAmount(context, possession, -count, Owner, null);
        await PlayerCmd.GainEnergy(count, player);
    }
}
