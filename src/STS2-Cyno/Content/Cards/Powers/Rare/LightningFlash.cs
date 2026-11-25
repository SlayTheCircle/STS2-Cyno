namespace CynoMod.Content.Cards;

/// <summary>电光石火：按原案与升级表实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class LightningFlash : CynoCardBase
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[] { HoverTipFactory.FromPower<StrengthPower>() };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() {  };
            CynoKeywords.AddTo(result, CynoKeywords.Possession);
            return result;
        }
    }

    public LightningFlash() : base(1, CardType.Power, CardRarity.Rare, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<LightningFlashPower>(context, Owner.Creature, 1, Owner.Creature, this);
        if (IsUpgraded) await PowerCmd.Apply<PossessionPower>(context, Owner.Creature, 2, Owner.Creature, this);
    }
    protected override void OnUpgrade()
    {

    }
}
