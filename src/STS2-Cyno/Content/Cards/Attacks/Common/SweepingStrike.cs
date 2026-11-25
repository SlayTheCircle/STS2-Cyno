namespace CynoMod.Content.Cards;

/// <summary>横扫打击：按原案与升级表实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class SweepingStrike : CynoCardBase
{
    public override bool HasTimingOneText => true;
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[] { HoverTipFactory.FromPower<StrengthPower>() };
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DamageVar(5m, ValueProp.Move) };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() {  };
            CynoKeywords.AddTo(result, CynoKeywords.Timing);
            return result;
        }
    }
    protected override HashSet<CardTag> CanonicalTags => new() { CardTag.Strike };

    public SweepingStrike() : base(1, CardType.Attack, CardRarity.Common, TargetType.AllEnemies) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).TargetingAllOpponents(CombatState!).WithHitFx("vfx/vfx_attack_slash").Execute(context);
        await CynoEffects.Timing(context, play, 1, async () =>
        {
        await PowerCmd.Apply<StrengthPower>(context, Owner.Creature, 1, Owner.Creature, this);

        });
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Damage"].UpgradeValueBy(3m);
    }
}
