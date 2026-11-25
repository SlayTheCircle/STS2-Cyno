namespace CynoMod.Content.Cards;

/// <summary>履行责任：按原案与升级表实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class FulfillDuty : CynoCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DynamicVar("Possession", 1m) };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() { CardKeyword.Ethereal };
            CynoKeywords.AddTo(result, CynoKeywords.Possession);
            return result;
        }
    }

    public FulfillDuty() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<PossessionPower>(context, Owner.Creature, DynamicVars["Possession"].BaseValue, Owner.Creature, this);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Possession"].UpgradeValueBy(1m);
    }
}
