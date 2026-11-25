namespace CynoMod.Content.Relics;

[RegisterRelic(typeof(CynoRelicPool))]
public sealed class Briefcase : CynoRelicBase
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new[] { HoverTipFactory.FromKeyword(CardKeyword.Retain), HoverTipFactory.FromPower<DexterityPower>() };
    public override async Task BeforeSideTurnEnd(PlayerChoiceContext context, CombatSide side, IEnumerable<Creature> participants)
    {
        if (!participants.Contains(Owner.Creature)) return;
        var selected = (await CardSelectCmd.FromHand(context, Owner,
            new CardSelectorPrefs(new LocString("card_selection", "STS2_CYNO_BRIEFCASE_RETAIN"), 0, 2), null, this)).ToArray();
        foreach (CardModel card in selected) card.GiveSingleTurnRetain();
        await PowerCmd.Apply<BriefcaseNextTurnPower>(context, Owner.Creature, selected.Length, Owner.Creature, null);
    }
}
