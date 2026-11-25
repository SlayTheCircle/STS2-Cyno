namespace CynoMod.Content.Cards;

/// <summary>岿然不动：按原案与升级表实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class Unshakable : CynoCardBase
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[] { HoverTipFactory.FromPower<WeakPower>() };
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new BlockVar(15m, ValueProp.Move), new DynamicVar("Weak", 1m) };
    public override bool GainsBlock => true;
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() {  };
            CynoKeywords.AddTo(result, CynoKeywords.Timing);
            return result;
        }
    }

    public Unshakable() : base(2, CardType.Skill, CardRarity.Rare, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        foreach (var enemy in CombatState!.HittableEnemies.ToArray()) await PowerCmd.Apply<WeakPower>(context, enemy, DynamicVars["Weak"].IntValue, Owner.Creature, this);
        await PowerCmd.Apply<TimingNextTurnPower>(context, Owner.Creature, 1, Owner.Creature, this);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Block"].UpgradeValueBy(5m);
        DynamicVars["Weak"].UpgradeValueBy(1m);
    }
}
