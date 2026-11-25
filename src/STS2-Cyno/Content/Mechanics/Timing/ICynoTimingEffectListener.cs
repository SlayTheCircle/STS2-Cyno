namespace CynoMod.Content.Mechanics;
public interface ICynoTimingEffectListener
{
    Task AfterTimingEffect(PlayerChoiceContext context, CardPlay play, int timing, int? previousTiming, bool firstThisTurn);
}
