namespace CynoMod.Content.Cards;

/// <summary>交错之魂：按原案与升级表实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class CrossedSouls : CynoCardBase
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[] { HoverTipFactory.FromPower<VulnerablePower>() };
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DamageVar(8m, ValueProp.Move), new CardsVar(2), new BlockVar(10m, ValueProp.Move), new DynamicVar("Vulnerable", 2m), new DynamicVar("Energy", 1m) };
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
    public CrossedSouls() : base(0, CardType.Attack, CardRarity.Ancient, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await CynoEffects.Timing(context, play, 3, async () =>
        {
        await PowerCmd.Apply<VulnerablePower>(context, play.Target!, DynamicVars["Vulnerable"].IntValue, Owner.Creature, this);
        });
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target!).WithHitFx("vfx/vfx_attack_slash").Execute(context);
        await CynoEffects.Timing(context, play, 1, async () =>
        {
            await CardPileCmd.Draw(context, DynamicVars.Cards.IntValue, Owner);
        });
        await CynoEffects.Timing(context, play, 2, async () =>
        {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        });
        await CynoEffects.Timing(context, play, 4, async () =>
        {
            await PlayerCmd.GainEnergy(DynamicVars["Energy"].IntValue, Owner);
        });
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Damage"].UpgradeValueBy(2m);
        DynamicVars["Cards"].UpgradeValueBy(1m);
        DynamicVars["Block"].UpgradeValueBy(3m);
        DynamicVars["Vulnerable"].UpgradeValueBy(1m);
        DynamicVars["Energy"].UpgradeValueBy(1m);
    }
}
