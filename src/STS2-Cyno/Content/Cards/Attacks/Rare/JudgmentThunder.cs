namespace CynoMod.Content.Cards;

/// <summary>审判雷鸣：按原案与升级表实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class JudgmentThunder : CynoCardBase
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[] { HoverTipFactory.FromPower<StrengthPower>() };
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DamageVar(11m, ValueProp.Move), new DynamicVar("Multiplier", 3m) };

#if MOD_GAME_0107_1
    public override decimal ModifyDamageAdditive(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource)
#else
    public override decimal ModifyDamageAdditive(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
#endif
        => cardSource == this && dealer == Owner.Creature && props.IsPoweredAttack()
            ? (Owner.Creature.GetPower<StrengthPower>()?.Amount ?? 0) * (DynamicVars["Multiplier"].IntValue - 1) : 0;
    public JudgmentThunder() : base(2, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target!).WithHitFx("vfx/vfx_attack_slash").Execute(context);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Damage"].UpgradeValueBy(3m);
        DynamicVars["Multiplier"].UpgradeValueBy(1m);
    }
}
