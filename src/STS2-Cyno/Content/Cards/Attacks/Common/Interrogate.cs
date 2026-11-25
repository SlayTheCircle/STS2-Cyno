namespace CynoMod.Content.Cards;

/// <summary>严刑拷问：按原案与升级表实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class Interrogate : CynoCardBase
{
    public override bool HasTimingOneText => true;
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[] { HoverTipFactory.FromPower<WeakPower>(), HoverTipFactory.FromPower<VulnerablePower>() };
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DamageVar(9m, ValueProp.Move), new DynamicVar("Weak", 1m) };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() {  };
            CynoKeywords.AddTo(result, CynoKeywords.Timing);
            return result;
        }
    }

    public Interrogate() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target!).WithHitFx("vfx/vfx_attack_slash").Execute(context);
        await PowerCmd.Apply<WeakPower>(context, play.Target!, DynamicVars["Weak"].BaseValue, Owner.Creature, this);
        await CynoEffects.Timing(context, play, 1, async () =>
        {
        await PowerCmd.Apply<VulnerablePower>(context, play.Target!, 1, Owner.Creature, this);

        });
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Damage"].UpgradeValueBy(2m);
        DynamicVars["Weak"].UpgradeValueBy(1m);
    }
}
