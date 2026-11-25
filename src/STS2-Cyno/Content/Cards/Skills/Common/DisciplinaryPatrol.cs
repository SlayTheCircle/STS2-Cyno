namespace CynoMod.Content.Cards;

/// <summary>风纪巡守：按原案与升级表实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class DisciplinaryPatrol : CynoCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new BlockVar(4m, ValueProp.Move) };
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
    public DisciplinaryPatrol() : base(0, CardType.Skill, CardRarity.Common, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        await CynoEffects.Timing(context, play, 1, async () =>
        {
            if (Pile?.Type != PileType.Hand) await CardPileCmd.Add(this, PileType.Hand);
        });
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Block"].UpgradeValueBy(2m);
    }
}
