namespace CynoMod.Content.Cards;

/// <summary>灰烬之灵：按原案与升级表实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class AshenSpirit : CynoCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DynamicVar("BaseDamage", 10m), new DynamicVar("PerPossession", 6m), new CalculationBaseVar(10m), new ExtraDamageVar(6m),
        new CalculatedDamageVar(ValueProp.Move).WithMultiplier((card, _) => card.Owner.Creature.GetPower<PossessionPower>()?.Amount ?? 0) };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() {  };
            CynoKeywords.AddTo(result, CynoKeywords.Possession);
            return result;
        }
    }

    public AshenSpirit() : base(2, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await DamageCmd.Attack(DynamicVars.CalculatedDamage).FromCard(this, play).Targeting(play.Target!).WithHitFx("vfx/vfx_attack_slash").Execute(context);
        if (Owner.Creature.GetPower<PossessionPower>() is { } possession) await PowerCmd.Remove(possession);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["BaseDamage"].UpgradeValueBy(4m);
        DynamicVars.CalculationBase.UpgradeValueBy(4m);
        DynamicVars.ExtraDamage.UpgradeValueBy(2m);
        DynamicVars["PerPossession"].UpgradeValueBy(2m);
    }
}
