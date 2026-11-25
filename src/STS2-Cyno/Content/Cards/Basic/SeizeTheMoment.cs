namespace CynoMod.Content.Cards;

/// <summary>把握时机：按原案与升级表实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
[RegisterArchaicToothTranscendence(typeof(CrossedSouls))]
public sealed class SeizeTheMoment : CynoCardBase
{
    public override bool HasTimingOneText => true;
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[] { HoverTipFactory.FromPower<WeakPower>(), HoverTipFactory.FromPower<VulnerablePower>() };
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DamageVar(8m, ValueProp.Move), new DynamicVar("Debuff", 1m) };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() {  };
            CynoKeywords.AddTo(result, CynoKeywords.Timing);
            return result;
        }
    }

    public SeizeTheMoment() : base(1, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target!).WithHitFx("vfx/vfx_attack_slash").Execute(context);
        await CynoEffects.Timing(context, play, 1, async () =>
        {
            await PowerCmd.Apply<WeakPower>(context, play.Target!, DynamicVars["Debuff"].BaseValue, Owner.Creature, this);
            await PowerCmd.Apply<VulnerablePower>(context, play.Target!, DynamicVars["Debuff"].BaseValue, Owner.Creature, this);

        });
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Damage"].UpgradeValueBy(4m);
        DynamicVars["Debuff"].UpgradeValueBy(1m);
    }
}
