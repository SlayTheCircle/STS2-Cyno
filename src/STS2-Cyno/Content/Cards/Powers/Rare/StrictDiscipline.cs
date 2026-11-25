namespace CynoMod.Content.Cards;

/// <summary>纪律严明：按原案与升级表实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class StrictDiscipline : CynoCardBase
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

    public StrictDiscipline() : base(2, CardType.Power, CardRarity.Rare, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {

        var power = await PowerCmd.Apply<StrictDisciplinePower>(context, Owner.Creature, 1, Owner.Creature, this);
        if (power is not null) await power.Check(context);
    }
    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
