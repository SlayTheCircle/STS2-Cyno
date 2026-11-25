namespace CynoMod.Content.Cards;

/// <summary>一以贯之：按原案与升级表实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class UnbrokenConsistency : CynoCardBase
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
    public override bool HasTimingOneText => true;
    public UnbrokenConsistency() : base(1, CardType.Power, CardRarity.Rare, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<UnbrokenConsistencyPower>(context, Owner.Creature, 1, Owner.Creature, this);
    }
    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Innate); AddKeyword(CardKeyword.Retain);
    }
}
