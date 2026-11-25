namespace CynoMod.Content.Cards;

/// <summary>无我入定：按原案与升级表实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class EgolessMeditation : CynoCardBase
{
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() { CardKeyword.Exhaust };
            CynoKeywords.AddTo(result, CynoKeywords.Possession);
            return result;
        }
    }
    protected override bool HasEnergyCostX => true;
    public EgolessMeditation() : base(0, CardType.Skill, CardRarity.Rare, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {

        await PowerCmd.Apply<PossessionPower>(context, Owner.Creature, ResolveEnergyXValue(), Owner.Creature, this);
        if (!IsUpgraded) PlayerCmd.EndTurn(Owner, canBackOut: false);
    }
    protected override void OnUpgrade()
    {

    }
}
