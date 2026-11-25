namespace CynoMod.Content.Cards;

/// <summary>晴天霹雳：按原案与升级表实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class ClearSkyBolt : CynoCardBase
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[] { HoverTipFactory.FromPower<StrengthPower>() };
    private CardPlay? _resolvingPlay;
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DynamicVar("BaseDamage", 18m), new DynamicVar("Bonus", 3m), new DynamicVar("Strength", 1m), new CalculationBaseVar(18m), new ExtraDamageVar(3m),
        new CalculatedDamageVar(ValueProp.Move).WithMultiplier((card, _) => CombatManager.Instance.History.CardPlaysStarted
            .Any(e => e.Actor == card.Owner.Creature && e.HappenedThisTurn(card.CombatState) && e.CardPlay.Card.Type == CardType.Attack
                && e.CardPlay != ((ClearSkyBolt)card)._resolvingPlay) ? 0m : 1m) };

    public ClearSkyBolt() : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);

        bool first = !CombatManager.Instance.History.CardPlaysStarted.Any(e => e.Actor == Owner.Creature && e.HappenedThisTurn(CombatState) && e.CardPlay != play && e.CardPlay.Card.Type == CardType.Attack);
        CardPlay? previous = _resolvingPlay;
        _resolvingPlay = play;
        try
        {
            await DamageCmd.Attack(DynamicVars.CalculatedDamage).FromCard(this, play).Targeting(play.Target!).WithHitFx("vfx/vfx_attack_slash").Execute(context);
        }
        finally { _resolvingPlay = previous; }
        if (first) await PowerCmd.Apply<StrengthPower>(context, Owner.Creature, DynamicVars["Strength"].IntValue, Owner.Creature, this);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["BaseDamage"].UpgradeValueBy(4m);
        DynamicVars.CalculationBase.UpgradeValueBy(4m);
        DynamicVars.ExtraDamage.UpgradeValueBy(1m);
        DynamicVars["Bonus"].UpgradeValueBy(1m);
        DynamicVars["Strength"].UpgradeValueBy(1m);
    }
}
