namespace CynoMod.Content.Relics;

[RegisterRelic(typeof(CynoRelicPool))]
public sealed class SecretTomeBox : CynoRelicBase
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext context, Player player)
    {
        if (player != Owner) return;
        CardModel? drawn = await CardPileCmd.Draw(context, player);
        if (drawn is not null && !drawn.EnergyCost.CostsX) drawn.EnergyCost.AddThisTurn(-1);
    }
}
