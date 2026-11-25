namespace CynoMod.Content.Cards;

/// <summary>不怒自威：按平衡性调整稿实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class QuietAuthority : CynoCardBase
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[] { HoverTipFactory.FromPower<StrengthPower>() };
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DynamicVar("Strength", 1m), new DynamicVar("Heal", 1m) };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() { CardKeyword.Retain };
            CynoKeywords.AddTo(result, CynoKeywords.Timing);
            return result;
        }
    }

    public QuietAuthority() : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (Owner.Creature.GetPower<TimingPower>() is { } timing)
        {
            int previous = timing.Amount;
            await timing.Set(context, 1, reset: true);
            int reduced = Math.Max(0, previous - CynoTiming.Current(Owner));
            await PowerCmd.Apply<StrengthPower>(context, Owner.Creature, DynamicVars["Strength"].IntValue, Owner.Creature, this);
            if (reduced > 0) await CreatureCmd.Heal(Owner.Creature, reduced * DynamicVars["Heal"].IntValue);
            return;
        }
        await PowerCmd.Apply<StrengthPower>(context, Owner.Creature, DynamicVars["Strength"].IntValue, Owner.Creature, this);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Strength"].UpgradeValueBy(1m);
    }
}
