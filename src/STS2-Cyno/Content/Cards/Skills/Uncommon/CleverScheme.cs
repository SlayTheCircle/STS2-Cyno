namespace CynoMod.Content.Cards;

/// <summary>略施巧计：按原案与升级表实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class CleverScheme : CynoCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DynamicVar("Energy", 3m), new CardsVar(3) };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() {  };
            CynoKeywords.AddTo(result, CynoKeywords.Timing);
            return result;
        }
    }

    public CleverScheme() : base(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {

        bool immediate = await CynoEffects.Timing(context, play, 3, async () =>
        {
            await PlayerCmd.GainEnergy(DynamicVars["Energy"].IntValue, Owner);
            await CardPileCmd.Draw(context, DynamicVars.Cards.IntValue, Owner);
            if (Pile?.Type != PileType.Exhaust) await CardCmd.Exhaust(context, this);
        });
        if (!immediate)
        {
            await PowerCmd.Apply<EnergyNextTurnPower>(context, Owner.Creature, DynamicVars["Energy"].IntValue, Owner.Creature, this);
            await PowerCmd.Apply<DrawCardsNextTurnPower>(context, Owner.Creature, DynamicVars.Cards.IntValue, Owner.Creature, this);
        }
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Energy"].UpgradeValueBy(1m);
        DynamicVars["Cards"].UpgradeValueBy(2m);
    }
}
