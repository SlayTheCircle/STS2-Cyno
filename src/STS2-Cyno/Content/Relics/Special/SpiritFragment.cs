namespace CynoMod.Content.Relics;

[RegisterRelic(typeof(CynoRelicPool))]
public sealed class SpiritFragment : CynoRelicBase
{
    public override RelicRarity Rarity => RelicRarity.Rare;

    protected override IEnumerable<string> RegisteredKeywordIds => new[] { CynoKeywords.Possession };
    public override async Task AfterTakingExtraTurn(Player player)
    {
        if (player == Owner) await PowerCmd.Apply<PossessionPower>(new ThrowingPlayerChoiceContext(), Owner.Creature, 2, Owner.Creature, null);
    }
}
