namespace CynoMod.Content.Cards;

/// <summary>依法批捕：按原案与升级表实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class ArrestByLaw : CynoCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DamageVar(7m, ValueProp.Move), new CardsVar(2) };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() { CardKeyword.Retain };
            CynoKeywords.AddTo(result, CynoKeywords.Justice);
            return result;
        }
    }
    public override bool IsJustice => true;
    public ArrestByLaw() : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target!).WithHitFx("vfx/vfx_attack_slash").Execute(context);
        await CynoEffects.Justice(context, play, 3, async () =>
        {
        await CardPileCmd.Draw(context, DynamicVars.Cards.BaseValue, Owner);

        });
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Damage"].UpgradeValueBy(1m);
        DynamicVars["Cards"].UpgradeValueBy(1m);
    }
}
