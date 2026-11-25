namespace CynoMod.Content.Mechanics;
public interface ICynoJusticeListener
{
    Task AfterJusticeEffect(PlayerChoiceContext context, CardPlay play);
}
