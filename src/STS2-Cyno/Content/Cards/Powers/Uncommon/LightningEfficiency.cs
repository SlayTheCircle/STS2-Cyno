namespace CynoMod.Content.Cards;

/// <summary>雷厉风行：按平衡性调整稿实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class LightningEfficiency : CynoCardBase
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[] { HoverTipFactory.FromPower<DexterityPower>() };
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DynamicVar("Dexterity", 1m) };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() {  };
            CynoKeywords.AddTo(result, CynoKeywords.Timing);
            return result;
        }
    }

    public LightningEfficiency() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<LightningEfficiencyPower>(context, Owner.Creature, DynamicVars["Dexterity"].IntValue, Owner.Creature, this);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Dexterity"].UpgradeValueBy(1m);
    }
}
