namespace CynoMod.Content.Cards;

/// <summary>尽在掌握：按原案与升级表实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class AllInHand : CynoCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DynamicVar("Possession", 1m), new DynamicVar("Bonus", 1m) };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() {  };
            CynoKeywords.AddTo(result, CynoKeywords.Justice, CynoKeywords.Possession);
            return result;
        }
    }
    public override bool IsJustice => true;
    public AllInHand() : base(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<PossessionPower>(context, Owner.Creature, DynamicVars["Possession"].BaseValue, Owner.Creature, this);
        await CynoEffects.Justice(context, play, 2, async () =>
        {
        await PowerCmd.Apply<PossessionPower>(context, Owner.Creature, DynamicVars["Bonus"].BaseValue, Owner.Creature, this);

        });
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Bonus"].UpgradeValueBy(1m);
    }
}
