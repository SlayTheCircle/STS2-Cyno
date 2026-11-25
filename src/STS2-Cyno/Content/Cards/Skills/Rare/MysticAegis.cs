namespace CynoMod.Content.Cards;

/// <summary>秘仪加护：按平衡性调整稿实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class MysticAegis : CynoCardBase
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[] { HoverTipFactory.FromPower<StrengthPower>() };
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DynamicVar("PerStrength", 1m) };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() {  };
            CynoKeywords.AddTo(result, CynoKeywords.Possession);
            return result;
        }
    }

    public MysticAegis() : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        int count = Owner.Creature.GetPower<PossessionPower>()?.Amount ?? 0;
        if (Owner.Creature.GetPower<PossessionPower>() is { } possession) await PowerCmd.Remove(possession);
        await PowerCmd.Apply<StrengthPower>(context, Owner.Creature, count * DynamicVars["PerStrength"].IntValue, Owner.Creature, this);
    }
    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
