namespace CynoMod.Content.Cards;

/// <summary>天罗地网：按原案与升级表实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class ClosingNet : CynoCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new BlockVar(6m, ValueProp.Move), new CardsVar(1) };
    public override bool GainsBlock => true;

    public ClosingNet() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {

        var chosen = await CardSelectCmd.FromHand(context, Owner, new CardSelectorPrefs(CardSelectorPrefs.ExhaustSelectionPrompt, 1), null, this);
        foreach (var selected in chosen) await CardCmd.Exhaust(context, selected);
        await CardPileCmd.Draw(context, DynamicVars.Cards.BaseValue, Owner);
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Block"].UpgradeValueBy(3m);
    }
}
