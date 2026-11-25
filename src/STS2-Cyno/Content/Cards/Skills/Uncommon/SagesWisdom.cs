namespace CynoMod.Content.Cards;

/// <summary>先贤智慧：按平衡性调整稿实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class SagesWisdom : CynoCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DynamicVar("Possession", 2m) };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() { CardKeyword.Exhaust };
            CynoKeywords.AddTo(result, CynoKeywords.Possession);
            return result;
        }
    }

    public SagesWisdom() : base(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<PossessionPower>(context, Owner.Creature, DynamicVars["Possession"].BaseValue, Owner.Creature, this);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Possession"].UpgradeValueBy(1m);
    }
}
