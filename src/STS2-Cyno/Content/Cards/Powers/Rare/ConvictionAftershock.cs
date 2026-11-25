namespace CynoMod.Content.Cards;

/// <summary>断罪余威：按原案与升级表实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class ConvictionAftershock : CynoCardBase
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[] { HoverTipFactory.FromPower<StrengthPower>() };

    public ConvictionAftershock() : base(3, CardType.Power, CardRarity.Rare, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<ConvictionAftershockPower>(context, Owner.Creature, 1, Owner.Creature, this);
    }
    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
