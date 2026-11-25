namespace CynoMod.Content.Cards;

/// <summary>就地正法：按原案与升级表实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class SummaryJustice : CynoCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DamageVar(7m, ValueProp.Move), new BlockVar(4m, ValueProp.Move) };
    public override bool GainsBlock => true;
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() {  };
            CynoKeywords.AddTo(result, CynoKeywords.Justice);
            return result;
        }
    }
    public override bool IsJustice => true;
    public SummaryJustice() : base(1, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target!).WithHitFx("vfx/vfx_attack_slash").Execute(context);
        await CynoEffects.Justice(context, play, 2, async () =>
        {
            await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);

        });
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Damage"].UpgradeValueBy(3m);
        DynamicVars["Block"].UpgradeValueBy(3m);
    }
}
