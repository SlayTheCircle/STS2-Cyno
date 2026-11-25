namespace CynoMod.Content.Cards;

/// <summary>蛛丝马迹：按原案与升级表实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class Clues : CynoCardBase
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[] { HoverTipFactory.FromPower<StrengthPower>() };
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DynamicVar("PerPossession", 3m) };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() {  };
            CynoKeywords.AddTo(result, CynoKeywords.Possession);
            return result;
        }
    }

    public Clues() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {

        var selected = (await CardSelectCmd.FromHand(context, Owner, new CardSelectorPrefs(CardSelectorPrefs.ExhaustSelectionPrompt, 0, 3), null, this)).ToArray();
        int cost = selected.Sum(c => Math.Max(0, c.EnergyCost.GetWithModifiers(CostModifiers.All)));
        foreach (var card in selected) await CardCmd.Exhaust(context, card);
        await PowerCmd.Apply<PossessionPower>(context, Owner.Creature, cost / DynamicVars["PerPossession"].IntValue, Owner.Creature, this);
        await PowerCmd.Apply<StrengthPower>(context, Owner.Creature, selected.Length, Owner.Creature, this);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["PerPossession"].UpgradeValueBy(-1m);
    }
}
