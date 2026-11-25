namespace CynoMod.Content.Cards;

/// <summary>运筹帷幄：按原案与升级表实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class StrategicPlanning : CynoCardBase
{
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() { CardKeyword.Ethereal };
            CynoKeywords.AddTo(result, CynoKeywords.Possession);
            return result;
        }
    }

    public StrategicPlanning() : base(3, CardType.Skill, CardRarity.Rare, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<IntangiblePower>(context, Owner.Creature, 1, Owner.Creature, this);
        if (Owner.Creature.GetPower<PossessionPower>() is { } possession)
            await PowerCmd.ModifyAmount(context, possession, -Math.Min(2, possession.Amount), Owner.Creature, this);
    }
    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
