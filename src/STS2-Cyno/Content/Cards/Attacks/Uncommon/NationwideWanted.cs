namespace CynoMod.Content.Cards;

/// <summary>全境通缉：按原案与升级表实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class NationwideWanted : CynoCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DamageVar(6m, ValueProp.Move) };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() {  };
            CynoKeywords.AddTo(result, CynoKeywords.Timing);
            return result;
        }
    }

    public NationwideWanted() : base(0, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target!).WithHitFx("vfx/vfx_attack_slash").Execute(context);
        await CynoEffects.Timing(context, play, 3, async () =>
        {
        await DamageCmd.Attack(6).FromCard(this, play).Targeting(play.Target!).WithHitFx("vfx/vfx_attack_slash").Execute(context);
            if (Pile?.Type != PileType.Exhaust) await CardCmd.Exhaust(context, this);
        });
        await CynoEffects.Timing(context, play, 4, async () =>
        {

            await CardPileCmd.AddGeneratedCardToCombat(CreateClone(), PileType.Draw, Owner);
        });
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Damage"].UpgradeValueBy(4m);
    }
}
