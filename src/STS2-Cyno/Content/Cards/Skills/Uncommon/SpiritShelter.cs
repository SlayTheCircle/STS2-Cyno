namespace CynoMod.Content.Cards;

/// <summary>跋灵庇护：按原案与升级表实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class SpiritShelter : CynoCardBase
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[] { HoverTipFactory.FromPower<VulnerablePower>() };
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new BlockVar(8m, ValueProp.Move), new DynamicVar("PerVulnerable", 2m) };
    public override bool GainsBlock => true;
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() {  };
            CynoKeywords.AddTo(result, CynoKeywords.Possession);
            return result;
        }
    }

    public SpiritShelter() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        int vulnerable = (Owner.Creature.GetPower<PossessionPower>()?.Amount ?? 0) / DynamicVars["PerVulnerable"].IntValue;
        if (vulnerable > 0) foreach (var enemy in CombatState!.HittableEnemies.ToArray()) await PowerCmd.Apply<VulnerablePower>(context, enemy, vulnerable, Owner.Creature, this);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Block"].UpgradeValueBy(2m);
        DynamicVars["PerVulnerable"].UpgradeValueBy(-1m);
    }
}
