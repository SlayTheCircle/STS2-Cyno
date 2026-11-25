namespace CynoMod.Content.Mechanics;
internal static class CynoBlockCommands
{
    public static Task Lose(PlayerChoiceContext context, Creature target, decimal amount, Creature? remover)
    {
#if MOD_GAME_0107_1
        return CreatureCmd.LoseBlock(target, amount);
#else
        return CreatureCmd.LoseBlock(context, target, amount, remover);
#endif
    }
}
