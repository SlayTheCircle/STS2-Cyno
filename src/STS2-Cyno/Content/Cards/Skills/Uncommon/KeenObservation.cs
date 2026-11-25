namespace CynoMod.Content.Cards;

/// <summary>明察秋毫：按原案与升级表实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class KeenObservation : CynoCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new BlockVar(6m, ValueProp.Move) };
    public override bool GainsBlock => true;
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() {  };
            CynoKeywords.AddTo(result, CynoKeywords.Timing);
            return result;
        }
    }

    public KeenObservation() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        if (Owner.Creature.GetPower<TimingPower>() is { } timing) timing.LockedThisTurn = true;
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Block"].UpgradeValueBy(3m);
        AddKeyword(CardKeyword.Retain);
    }
}
