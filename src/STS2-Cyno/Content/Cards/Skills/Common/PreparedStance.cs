namespace CynoMod.Content.Cards;

/// <summary>严阵以待：按原案与升级表实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class PreparedStance : CynoCardBase
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[] { HoverTipFactory.FromPower<StrengthPower>() };
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DynamicVar("Strength", 2m) };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() { CardKeyword.Exhaust };
            return result;
        }
    }

    public PreparedStance() : base(0, CardType.Skill, CardRarity.Common, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<PreparedStanceStrengthPower>(context, Owner.Creature, DynamicVars["Strength"].IntValue, Owner.Creature, this);
        await CardPileCmd.AddGeneratedCardToCombat(CreateClone(), PileType.Draw, Owner);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Strength"].UpgradeValueBy(1m);
    }
}
