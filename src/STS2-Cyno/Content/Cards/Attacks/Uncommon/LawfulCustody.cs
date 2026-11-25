namespace CynoMod.Content.Cards;

/// <summary>依律处置：按原案与升级表实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class LawfulCustody : CynoCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DamageVar(13m, ValueProp.Move) };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() {  };
            CynoKeywords.AddTo(result, CynoKeywords.Justice, CynoKeywords.Possession);
            return result;
        }
    }
    public override bool IsJustice => true;
    public LawfulCustody() : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target!).WithHitFx("vfx/vfx_attack_slash").Execute(context);
        await CynoEffects.Justice(context, play, 3, async () =>
        {
        await PowerCmd.Apply<PossessionPower>(context, Owner.Creature, 1, Owner.Creature, this);

        });
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Damage"].UpgradeValueBy(4m);
    }
}
