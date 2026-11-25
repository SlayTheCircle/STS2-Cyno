namespace CynoMod.Content.Cards;

/// <summary>审判威严：按平衡性调整稿实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class JudicialMajesty : CynoCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DynamicVar("Guard", 2m) };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() {  };
            CynoKeywords.AddTo(result, CynoKeywords.Possession);
            return result;
        }
    }

    public JudicialMajesty() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<JudicialMajestyPower>(context, Owner.Creature, DynamicVars["Guard"].IntValue, Owner.Creature, this);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Guard"].UpgradeValueBy(1m);
    }
}
