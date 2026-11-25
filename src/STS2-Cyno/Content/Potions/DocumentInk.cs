using MegaCrit.Sts2.Core.Entities.Potions;
using CynoMod.Content.PotionPools;

namespace CynoMod.Content.Potions;

[RegisterPotion(typeof(CynoPotionPool))]
public sealed class DocumentInk : CynoPotionBase
{
    public override PotionRarity Rarity => PotionRarity.Rare;
    public override PotionUsage Usage => PotionUsage.AnyTime;
    public override TargetType TargetType => TargetType.Self;
    public override bool CanBeGeneratedInCombat => false;
    protected override async Task OnUse(PlayerChoiceContext context, Creature? target)
    {

        await CreatureCmd.GainMaxHp(Owner.Creature, 6);
        await CynoMod.Content.Compat.CynoHpLoss.Lose(context, Owner.Creature, 2);
    }
}
