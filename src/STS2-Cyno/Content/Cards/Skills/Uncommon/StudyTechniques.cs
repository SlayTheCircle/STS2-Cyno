namespace CynoMod.Content.Cards;

/// <summary>研习技巧：按原案与升级表实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class StudyTechniques : CynoCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new CardsVar(4) };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() {  };
            CynoKeywords.AddTo(result, CynoKeywords.Timing);
            return result;
        }
    }
    public override bool HasTimingOneText => true;
    public StudyTechniques() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {

        var drawn = (await CardPileCmd.Draw(context, DynamicVars.Cards.IntValue, Owner)).ToArray();
        await CynoEffects.Timing(context, play, new[] { 1, 3 }, async () =>
            await CardCmd.Discard(context, drawn.Where(c => c.Pile?.Type == PileType.Hand && c.EnergyCost.GetWithModifiers(CostModifiers.All) == 0)));
        await CynoEffects.Timing(context, play, new[] { 2, 4 }, async () =>
            await CardCmd.Discard(context, drawn.Where(c => c.Pile?.Type == PileType.Hand && c.EnergyCost.GetWithModifiers(CostModifiers.All) != 0)));
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Cards"].UpgradeValueBy(3m);
    }
}
