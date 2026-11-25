namespace CynoMod.Content.Relics;

[RegisterRelic(typeof(CynoRelicPool))]
[RegisterTouchOfOrobasRefinement(typeof(CompleteSpirit))]
public sealed class IncompleteSpirit : CynoRelicBase
{
    protected override IEnumerable<string> RegisteredKeywordIds => new[] { CynoKeywords.Possession };
    public override RelicRarity Rarity => RelicRarity.Starter;

    public override async Task BeforeCombatStart()
        => await PowerCmd.Apply<TimingPower>(new ThrowingPlayerChoiceContext(), Owner.Creature, 1, Owner.Creature, null);
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext context, Player player)
    {
        if (player == Owner) await PowerCmd.Apply<PossessionPower>(context, Owner.Creature, 1, Owner.Creature, null);
    }

}
