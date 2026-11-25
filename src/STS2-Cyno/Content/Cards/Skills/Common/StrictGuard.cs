namespace CynoMod.Content.Cards;

/// <summary>森严戒备：按原案与升级表实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class StrictGuard : CynoCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new BlockVar(7m, ValueProp.Move), new DynamicVar("ExtraBlock", 5m) };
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

    public StrictGuard() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        await CynoEffects.Timing(context, play, 2, async () =>
        {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars["ExtraBlock"].BaseValue, ValueProp.Move, play);

        });
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Block"].UpgradeValueBy(1m);
        DynamicVars["ExtraBlock"].UpgradeValueBy(2m);
        AddKeyword(CardKeyword.Retain);
    }
}
