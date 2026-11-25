namespace CynoMod.Content.Cards;

/// <summary>缉拿归案：按原案与升级表实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class BringToJustice : CynoCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DynamicVar("Guard", 4m), new DynamicVar("Possession", 1m) };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() {  };
            CynoKeywords.AddTo(result, CynoKeywords.Timing, CynoKeywords.Possession);
            return result;
        }
    }

    public BringToJustice() : base(1, CardType.Power, CardRarity.Rare, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {

        var power = await PowerCmd.Apply<BringToJusticePower>(context, Owner.Creature, DynamicVars["Guard"].IntValue, Owner.Creature, this);
        if (power is not null) power.Possession += DynamicVars["Possession"].IntValue;
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Guard"].UpgradeValueBy(2m);
        DynamicVars["Possession"].UpgradeValueBy(1m);
    }
}
