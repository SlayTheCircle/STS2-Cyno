namespace CynoMod.Content.Cards;

/// <summary>怒雷轰鸣：按平衡性调整稿实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class ThunderRoar : CynoCardBase
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[] { HoverTipFactory.FromPower<StrengthPower>() };
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DamageVar(12m, ValueProp.Move), new DynamicVar("Strength", 2m) };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() {  };
            CynoKeywords.AddTo(result, CynoKeywords.Timing);
            return result;
        }
    }

    public ThunderRoar() : base(3, CardType.Attack, CardRarity.Uncommon, TargetType.AllEnemies) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).TargetingAllOpponents(CombatState!).WithHitFx("vfx/vfx_attack_slash").Execute(context);
        await CynoEffects.Timing(context, play, 2, async () =>
        {
            await PowerCmd.Apply<ThunderRoarStrengthPower>(context, Owner.Creature, DynamicVars["Strength"].IntValue, Owner.Creature, this);
        });
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Damage"].UpgradeValueBy(3m);
        DynamicVars["Strength"].UpgradeValueBy(1m);
    }
}
