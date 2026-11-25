namespace CynoMod.Content.Cards;

/// <summary>初次警告：按原案与升级表实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class FirstWarning : CynoCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DamageVar(6m, ValueProp.Move), new DynamicVar("Possession", 1m) };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() { CardKeyword.Innate, CardKeyword.Exhaust };
            CynoKeywords.AddTo(result, CynoKeywords.Timing, CynoKeywords.Possession);
            return result;
        }
    }

    public FirstWarning() : base(0, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target!).WithHitFx("vfx/vfx_attack_slash").Execute(context);
        await CynoEffects.Timing(context, play, 4, async () =>
        {
        await PowerCmd.Apply<PossessionPower>(context, Owner.Creature, DynamicVars["Possession"].BaseValue, Owner.Creature, this);

        });
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Possession"].UpgradeValueBy(1m);
    }
}
