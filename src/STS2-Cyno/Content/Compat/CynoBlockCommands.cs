namespace CynoMod.Content.Mechanics;
internal static class CynoBlockCommands
{
    public static Task Lose(PlayerChoiceContext context, Creature target, decimal amount, Creature? remover)
    {
        return CreatureCmd.LoseBlock(context, target, amount, remover);
    }
}
