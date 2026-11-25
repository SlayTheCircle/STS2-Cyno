namespace CynoMod.Content.Mechanics;

public static class CynoTiming
{
    public static int Current(Player player) => player.Creature.GetPower<TimingPower>()?.Amount ?? 1;
    public static bool Empowered(Player player) => player.Creature.HasPower<PossessedTurnPower>();
    public static bool Matches(Player player, int value) => Empowered(player) || Current(player) == value;
    public static bool Justice(Player player, int threshold) => Empowered(player) || Current(player) >= threshold;
}
