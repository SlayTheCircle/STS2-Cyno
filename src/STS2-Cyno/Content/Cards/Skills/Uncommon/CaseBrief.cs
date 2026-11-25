namespace CynoMod.Content.Cards;

/// <summary>案情简报：按平衡性调整稿实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class CaseBrief : CynoCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new CardsVar(1), new DynamicVar("ReturnCards", 2m) };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() {  };
            CynoKeywords.AddTo(result, CynoKeywords.Possession);
            return result;
        }
    }

    public CaseBrief() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CardPileCmd.Draw(context, DynamicVars.Cards.BaseValue, Owner);
        int count = Math.Min(DynamicVars["ReturnCards"].IntValue, PileType.Hand.GetPile(Owner).Cards.Count);
        if (count > 0)
        {
            var selected = await CardSelectCmd.FromHand(context, Owner, new CardSelectorPrefs(SelectionScreenPrompt, count), null, this);
            await CardPileCmd.Add(selected, PileType.Draw, CardPilePosition.Top);
        }
        await PowerCmd.Apply<PossessionPower>(context, Owner.Creature, 1, Owner.Creature, this);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["ReturnCards"].UpgradeValueBy(-1m);
    }
}
