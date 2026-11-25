using MegaCrit.Sts2.Core.Entities.Potions;
using CynoMod.Content.PotionPools;

namespace CynoMod.Content.Potions;

[RegisterPotion(typeof(CynoPotionPool))]
public sealed class LicoriceJuice : CynoPotionBase
{
    public override PotionRarity Rarity => PotionRarity.Common;
    public override PotionUsage Usage => PotionUsage.CombatOnly;
    public override TargetType TargetType => TargetType.Self;
    protected override IEnumerable<string> RegisteredKeywordIds => new[] { CynoKeywords.Possession };
    protected override async Task OnUse(PlayerChoiceContext context, Creature? target)
    {
        await PowerCmd.Apply<PossessionPower>(context, Owner.Creature, 2, Owner.Creature, null);
    }
}
