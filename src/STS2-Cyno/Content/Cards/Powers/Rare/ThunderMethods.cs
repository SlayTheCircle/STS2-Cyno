namespace CynoMod.Content.Cards;

/// <summary>雷霆手段：按原案与升级表实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class ThunderMethods : CynoCardBase
{
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() {  };
            CynoKeywords.AddTo(result, CynoKeywords.Timing);
            return result;
        }
    }

    public ThunderMethods() : base(2, CardType.Power, CardRarity.Rare, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<ThunderMethodsPower>(context, Owner.Creature, 3, Owner.Creature, this);
    }
    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
