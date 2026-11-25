namespace CynoMod.Content.Cards;

/// <summary>震慑示意：按原案与升级表实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class IntimidatingGesture : CynoCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new CardsVar(1) };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() {  };
            CynoKeywords.AddTo(result, CynoKeywords.Justice);
            return result;
        }
    }

    public IntimidatingGesture() : base(2, CardType.Power, CardRarity.Rare, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<IntimidatingGesturePower>(context, Owner.Creature, DynamicVars.Cards.IntValue, Owner.Creature, this);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Cards"].UpgradeValueBy(1m);
    }
}
