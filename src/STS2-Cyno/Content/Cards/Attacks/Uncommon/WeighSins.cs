namespace CynoMod.Content.Cards;

/// <summary>称量罪业：按平衡性调整稿实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class WeighSins : CynoCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DamageVar(15m, ValueProp.Move), new DynamicVar("ExtraPossession", 1m) };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() {  };
            CynoKeywords.AddTo(result, CynoKeywords.Timing, CynoKeywords.Possession);
            return result;
        }
    }
    public override bool HasTimingOneText => true;
    public WeighSins() : base(3, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target!).WithHitFx("vfx/vfx_attack_slash").Execute(context);
        await PowerCmd.Apply<PossessionPower>(context, Owner.Creature, 1, Owner.Creature, this);
        await CynoEffects.Timing(context, play, 1, async () =>
        {
            await PowerCmd.Apply<PossessionPower>(context, Owner.Creature, DynamicVars["ExtraPossession"].IntValue, Owner.Creature, this);
            if (Pile?.Type != PileType.Exhaust) await CardCmd.Exhaust(context, this);
        });
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Damage"].UpgradeValueBy(5m);
        DynamicVars["ExtraPossession"].UpgradeValueBy(1m);
    }
}
