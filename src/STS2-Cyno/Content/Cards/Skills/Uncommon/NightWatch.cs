namespace CynoMod.Content.Cards;

/// <summary>秉烛照夜：按原案与升级表实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class NightWatch : CynoCardBase
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[] { HoverTipFactory.FromPower<WeakPower>() };
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new BlockVar(12m, ValueProp.Move), new CardsVar(1), new DynamicVar("Weak", 1m) };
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
    public NightWatch() : base(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        await CardPileCmd.Draw(context, DynamicVars.Cards.BaseValue, Owner);
        await CynoEffects.Justice(context, play, 3, async () =>
        {
        await PowerCmd.Apply<WeakPower>(context, CombatState!.HittableEnemies, DynamicVars["Weak"].BaseValue, Owner.Creature, this);

        });
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Block"].UpgradeValueBy(2m);
        DynamicVars["Cards"].UpgradeValueBy(1m);
        DynamicVars["Weak"].UpgradeValueBy(1m);
    }
}
