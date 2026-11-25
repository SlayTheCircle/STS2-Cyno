namespace CynoMod.Content.Cards;

/// <summary>铁面无私：按原案与升级表实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class ImpartialJustice : CynoCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DynamicVar("Guard", 5m) };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() {  };
            CynoKeywords.AddTo(result, CynoKeywords.Timing);
            return result;
        }
    }

    public ImpartialJustice() : base(1, CardType.Power, CardRarity.Rare, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<ImpartialJusticePower>(context, Owner.Creature, DynamicVars["Guard"].IntValue, Owner.Creature, this);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Guard"].UpgradeValueBy(3m);
    }
}
