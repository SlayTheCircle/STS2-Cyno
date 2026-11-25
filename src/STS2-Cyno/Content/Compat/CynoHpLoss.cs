namespace CynoMod.Content.Compat;

/// <summary>Unpowered HP loss: the newer Damage overload has a CardPlay parameter.</summary>
internal static class CynoHpLoss
{
    public static Task Lose(PlayerChoiceContext context, Creature target, decimal amount)
    {
        return CreatureCmd.Damage(context, target, amount, ValueProp.Unpowered | ValueProp.Unblockable, null, null, null);
    }
}
