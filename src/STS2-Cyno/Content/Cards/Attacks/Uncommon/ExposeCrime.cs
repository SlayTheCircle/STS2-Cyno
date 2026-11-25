namespace CynoMod.Content.Cards;

/// <summary>揭露罪行：按原案与升级表实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class ExposeCrime : CynoCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DamageVar(15m, ValueProp.Move), new DynamicVar("Heal", 3m) };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() {  };
            CynoKeywords.AddTo(result, CynoKeywords.Timing);
            return result;
        }
    }

    public ExposeCrime() : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target!).WithHitFx("vfx/vfx_attack_slash").Execute(context);
        if (Owner.Creature.GetPower<TimingPower>()?.TimingTriggeredThisTurn == true) await CreatureCmd.Heal(Owner.Creature, DynamicVars["Heal"].IntValue);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Damage"].UpgradeValueBy(5m);
        DynamicVars["Heal"].UpgradeValueBy(3m);
    }
}
