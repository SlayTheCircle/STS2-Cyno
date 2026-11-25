namespace CynoMod.Content.Cards;

/// <summary>怒发冲冠：按平衡性调整稿实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class RisingAnger : CynoCardBase
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[] { HoverTipFactory.FromPower<StrengthPower>() };
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DynamicVar("Possession", 3m), new DynamicVar("StrengthLoss", 5m), new DynamicVar("EnergyLoss", 2m) };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() { CardKeyword.Exhaust };
            CynoKeywords.AddTo(result, CynoKeywords.Possession);
            return result;
        }
    }

    public RisingAnger() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<PossessionPower>(context, Owner.Creature, DynamicVars["Possession"].IntValue, Owner.Creature, this);
        var penalty = await PowerCmd.Apply<AngerPenaltyPower>(context, Owner.Creature, DynamicVars["StrengthLoss"].IntValue, Owner.Creature, this);
        if (penalty is not null) penalty.EnergyPenalty += DynamicVars["EnergyLoss"].IntValue;
    }
    protected override void OnUpgrade()
    {
        DynamicVars["StrengthLoss"].UpgradeValueBy(-2m);
        DynamicVars["EnergyLoss"].UpgradeValueBy(-1m);
    }
}
