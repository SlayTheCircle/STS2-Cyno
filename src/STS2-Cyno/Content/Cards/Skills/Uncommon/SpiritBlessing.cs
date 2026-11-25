namespace CynoMod.Content.Cards;

/// <summary>跋灵祝佑：按原案与升级表实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class SpiritBlessing : CynoCardBase
{
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() { CardKeyword.Innate, CardKeyword.Exhaust };
            CynoKeywords.AddTo(result, CynoKeywords.Timing, CynoKeywords.Possession);
            return result;
        }
    }

    public SpiritBlessing() : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<PossessionPower>(context, Owner.Creature, 1, Owner.Creature, this);
        await CynoEffects.Timing(context, play, 4, async () =>
        {
            await CardPileCmd.AddGeneratedCardToCombat(CreateClone(), PileType.Discard, Owner);
        });
    }
    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}
