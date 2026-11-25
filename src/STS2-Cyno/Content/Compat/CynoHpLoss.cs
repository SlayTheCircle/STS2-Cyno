namespace CynoMod.Content.Compat;

/// <summary>Unpowered HP loss: the newer Damage overload has a CardPlay parameter.</summary>
internal static class CynoHpLoss
{
    public static Task Lose(PlayerChoiceContext context, Creature target, decimal amount)
    {
#if MOD_GAME_0107_1
        return CreatureCmd.Damage(context, target, amount, ValueProp.Unpowered | ValueProp.Unblockable, null, null);
#else
        return CreatureCmd.Damage(context, target, amount, ValueProp.Unpowered | ValueProp.Unblockable, null, null, null);
#endif
    }
}
