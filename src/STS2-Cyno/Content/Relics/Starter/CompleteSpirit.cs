namespace CynoMod.Content.Relics;

[RegisterRelic(typeof(CynoRelicPool))]
public sealed class CompleteSpirit : CynoRelicBase
{
    protected override IEnumerable<string> RegisteredKeywordIds => new[] { CynoKeywords.Possession };
    public override RelicRarity Rarity => RelicRarity.Ancient;
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext context, Player player)
    {
        if (player == Owner) await PowerCmd.Apply<PossessionPower>(context, Owner.Creature, 1, Owner.Creature, null);
    }

    public override async Task BeforeCombatStart()
    {
        PlayerChoiceContext context = new ThrowingPlayerChoiceContext();
        await PowerCmd.Apply<TimingPower>(context, Owner.Creature, 1, Owner.Creature, null);
        await PowerCmd.Apply<PossessionPower>(context, Owner.Creature, 2, Owner.Creature, null);
    }

}
