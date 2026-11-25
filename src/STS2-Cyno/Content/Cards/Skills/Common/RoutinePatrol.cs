namespace CynoMod.Content.Cards;

/// <summary>例行巡逻：按原案与升级表实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class RoutinePatrol : CynoCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new BlockVar(3m, ValueProp.Move), new CardsVar(1) };
    public override bool GainsBlock => true;
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() { CardKeyword.Innate, CardKeyword.Retain, CardKeyword.Exhaust };
            return result;
        }
    }

    public RoutinePatrol() : base(0, CardType.Skill, CardRarity.Common, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        await CardPileCmd.Draw(context, DynamicVars.Cards.BaseValue, Owner);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Block"].UpgradeValueBy(2m);
        DynamicVars["Cards"].UpgradeValueBy(1m);
    }
}
