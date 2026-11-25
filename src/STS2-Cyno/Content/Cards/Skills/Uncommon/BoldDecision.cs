namespace CynoMod.Content.Cards;

/// <summary>果敢决策：按原案与升级表实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class BoldDecision : CynoCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new CardsVar(1) };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() {  };
            CynoKeywords.AddTo(result, CynoKeywords.Timing);
            return result;
        }
    }

    public BoldDecision() : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {

        if (Owner.Creature.GetPower<TimingPower>() is { } timing) await timing.Set(context, 1, reset: true);
        var options = Owner.PlayerCombatState!.DrawPile.Cards.ToArray();
        if (options.Length == 0) return;
        var selected = await CardSelectCmd.FromSimpleGrid(context, options, Owner,
            new CardSelectorPrefs(SelectionScreenPrompt, Math.Min(options.Length, DynamicVars.Cards.IntValue)));
        await CardPileCmd.Add(selected, PileType.Hand);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Cards"].UpgradeValueBy(1m);
    }
}
