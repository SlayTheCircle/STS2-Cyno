namespace CynoMod.Content.Cards;

/// <summary>抛出引饵：按原案与升级表实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class ThrowBait : CynoCardBase
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[] { HoverTipFactory.FromPower<StrengthPower>(), HoverTipFactory.FromPower<WeakPower>() };
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DynamicVar("Strength", 1m) };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() {  };
            CynoKeywords.AddTo(result, CynoKeywords.Timing);
            return result;
        }
    }

    public ThrowBait() : base(1, CardType.Skill, CardRarity.Common, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await PowerCmd.Apply<WeakPower>(context, play.Target!, 2, Owner.Creature, this);
        await CynoEffects.Timing(context, play, new[] { 2, 4 }, async () =>
            await PowerCmd.Apply<StrengthPower>(context, Owner.Creature, DynamicVars["Strength"].IntValue, Owner.Creature, this));
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Strength"].UpgradeValueBy(1m);
    }
}
