namespace CynoMod.Content.Cards;

/// <summary>敏锐直觉：按原案与升级表实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class SharpIntuition : CynoCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new BlockVar(7m, ValueProp.Move) };
    public override bool GainsBlock => true;
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() {  };
            CynoKeywords.AddTo(result, CynoKeywords.Timing);
            return result;
        }
    }
    public override int ModifyCardPlayCount(CardModel card, Creature? target, int playCount)
    {
        if (card != this || !CynoTiming.Matches(Owner, 4)) return playCount;
        bool doubleReplay = Owner.Creature.HasPower<RepeatTimingPower>() && !CynoTiming.Matches(Owner, 2);
        return playCount + (doubleReplay ? 2 : 1);
    }
    public SharpIntuition() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        await CynoEffects.Timing(context, play, 2, async () =>
        {
        await PowerCmd.Apply<BufferPower>(context, Owner.Creature, 1, Owner.Creature, this);
            if (Pile?.Type != PileType.Exhaust) await CardCmd.Exhaust(context, this);
        });
        if (play.IsFirstInSeries) await CynoEffects.Timing(context, play, 4, () => Task.CompletedTask);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Block"].UpgradeValueBy(2m);
    }
}
