namespace CynoMod.Content.Cards;

/// <summary>神圣裁断：按原案与升级表实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
[RegisterDustyTomeCard(typeof(Characters.Cyno))]
public sealed class DivineJudgment : CynoCardBase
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

    public DivineJudgment() : base(2, CardType.Power, CardRarity.Ancient, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {

        var power = await PowerCmd.Apply<DivineJudgmentPower>(context, Owner.Creature, 1, Owner.Creature, this);
        if (power is not null) await power.Check(context);
    }
    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
