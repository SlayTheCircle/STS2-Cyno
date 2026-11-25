namespace CynoMod.Content.Mechanics;
public interface ICynoTimingChangedListener
{
    Task AfterTimingChanged(PlayerChoiceContext context, Player player, int previous, int current, bool reset);
}
