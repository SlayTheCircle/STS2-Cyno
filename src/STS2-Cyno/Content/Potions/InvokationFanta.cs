using MegaCrit.Sts2.Core.Entities.Potions;
using CynoMod.Content.PotionPools;

namespace CynoMod.Content.Potions;

[RegisterPotion(typeof(CynoPotionPool))]
public sealed class InvokationFanta : CynoPotionBase
{
    public override PotionRarity Rarity => PotionRarity.Uncommon;
    public override PotionUsage Usage => PotionUsage.CombatOnly;
    public override TargetType TargetType => TargetType.Self;
    protected override IEnumerable<string> RegisteredKeywordIds => new[] { CynoKeywords.Timing };
    protected override async Task OnUse(PlayerChoiceContext context, Creature? target)
    {

        await CardPileCmd.Draw(context, 3, Owner);
        if (Owner.Creature.GetPower<TimingPower>() is { } timing) await timing.Set(context, 1, reset: true);
    }
}
