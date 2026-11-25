namespace CynoMod.Content.Cards;

/// <summary>最终判决：按原案与升级表实现。</summary>
[RegisterCard(typeof(CynoCardPool))]
public sealed class FinalVerdict : CynoCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DamageVar(33m, ValueProp.Move), new DynamicVar("Threshold", 6m) };
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            HashSet<CardKeyword> result = new() {  };
            CynoKeywords.AddTo(result, CynoKeywords.Possession);
            return result;
        }
    }
    public override bool TryModifyEnergyCostInCombat(CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        modifiedCost = originalCost;
        if (card != this || (Owner.Creature.GetPower<PossessionPower>()?.Amount ?? 0) < DynamicVars["Threshold"].IntValue) return false;
        modifiedCost = Math.Max(0, originalCost - 1); return true;
    }
    public FinalVerdict() : base(3, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target!).WithHitFx("vfx/vfx_attack_slash").Execute(context);
    }
    protected override void OnUpgrade()
    {
        DynamicVars["Damage"].UpgradeValueBy(5m);
        DynamicVars["Threshold"].UpgradeValueBy(-1m);
    }
}
