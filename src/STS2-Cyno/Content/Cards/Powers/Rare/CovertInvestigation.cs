namespace CynoMod.Content.Cards;

/// <summary>隐匿调查：按平衡性调整稿实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class CovertInvestigation : CynoCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DynamicVar("Every", 3m), new DynamicVar("Gain", 1m) };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() {  };
            CynoKeywords.AddTo(result, CynoKeywords.Justice, CynoKeywords.Possession);
            return result;
        }
    }

    public CovertInvestigation() : base(2, CardType.Power, CardRarity.Rare, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        var power = await PowerCmd.Apply<CovertInvestigationPower>(context, Owner.Creature, DynamicVars["Gain"].IntValue, Owner.Creature, this);
        power?.AddRule(DynamicVars["Every"].IntValue, DynamicVars["Gain"].IntValue);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Every"].UpgradeValueBy(-1m);
        EnergyCost.UpgradeBy(-1);
    }
}
