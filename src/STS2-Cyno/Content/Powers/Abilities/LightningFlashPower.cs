namespace CynoMod.Content.Powers;
[RegisterPower]
public sealed class LightningFlashPower : CynoPowerBase
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext context, Player player)
    {
        if (player.Creature != Owner || Owner.GetPower<PossessionPower>() is not { Amount: >= 5 } possession) return;
        int consumed = possession.Amount - 4;
        await PowerCmd.ModifyAmount(context, possession, -consumed, Owner, null);
        await CardPileCmd.Draw(context, consumed * Amount, player);
        await PowerCmd.Apply<LightningFlashStrengthPower>(context, Owner, consumed * Amount, Owner, null);
    }
}
