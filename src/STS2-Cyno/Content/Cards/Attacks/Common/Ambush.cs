namespace CynoMod.Content.Cards;

/// <summary>蹲守埋伏：按原案与升级表实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class Ambush : CynoCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new BlockVar(7m, ValueProp.Move), new DynamicVar("DelayedDamage", 12m) };
    public override bool GainsBlock => true;

    public Ambush() : base(2, CardType.Attack, CardRarity.Common, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        await PowerCmd.Apply<AmbushPower>(context, Owner.Creature, DynamicVars["DelayedDamage"].IntValue, Owner.Creature, this);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Block"].UpgradeValueBy(1m);
        DynamicVars["DelayedDamage"].UpgradeValueBy(3m);
        EnergyCost.UpgradeBy(-1);
    }
}
