namespace CynoMod.Content.Cards;

/// <summary>大局为重：按原案与升级表实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class BigPicture : CynoCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new BlockVar(5m, ValueProp.Move), new DynamicVar("ExtraBlock", 4m), new DynamicVar("NextBlock", 6m) };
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
    public override bool HasTimingOneText => true;
    public BigPicture() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        await CynoEffects.Timing(context, play, 1, async () =>
        {
            await CreatureCmd.GainBlock(Owner.Creature, DynamicVars["ExtraBlock"].BaseValue, ValueProp.Move, play);
        });
        await CynoEffects.Timing(context, play, 3, async () =>
        {
        await PowerCmd.Apply<BlockNextTurnPower>(context, Owner.Creature, DynamicVars["NextBlock"].IntValue, Owner.Creature, this);
        });
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Block"].UpgradeValueBy(2m);
        DynamicVars["ExtraBlock"].UpgradeValueBy(1m);
        DynamicVars["NextBlock"].UpgradeValueBy(2m);
    }
}
