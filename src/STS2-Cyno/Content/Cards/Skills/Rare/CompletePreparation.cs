namespace CynoMod.Content.Cards;

/// <summary>万全准备：按平衡性调整稿实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class CompletePreparation : CynoCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DynamicVar("PerPossession", 3m), new DynamicVar("MaxCards", 3m) };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() { CardKeyword.Exhaust };
            CynoKeywords.AddTo(result, CynoKeywords.Possession);
            return result;
        }
    }

    public CompletePreparation() : base(0, CardType.Skill, CardRarity.Rare, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        var options = Owner.PlayerCombatState!.DrawPile.Cards.ToArray();
        int maxCards = Math.Min(DynamicVars["MaxCards"].IntValue, options.Length);
        var selected = (await CardSelectCmd.FromSimpleGrid(context, options, Owner,
            new CardSelectorPrefs(CardSelectorPrefs.ExhaustSelectionPrompt, 0, maxCards))).ToArray();
        foreach (var card in selected) await CardCmd.Exhaust(context, card);
        await PowerCmd.Apply<PossessionPower>(context, Owner.Creature, selected.Length / DynamicVars["PerPossession"].IntValue, Owner.Creature, this);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["PerPossession"].UpgradeValueBy(-1m);
        DynamicVars["MaxCards"].UpgradeValueBy(1m);
    }
}
