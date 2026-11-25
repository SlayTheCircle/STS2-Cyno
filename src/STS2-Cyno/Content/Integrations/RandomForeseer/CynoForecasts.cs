using CynoMod.Content.Cards;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Sts2Mod.Foreseer;

internal static class CynoForecasts
{
    public static void Subscribe(string modId)
        => ForeseerCardAdapter.Subscribe(modId, card => card is JudgmentThunder, Play);

    private static void Play(ForecastPlay forecast)
    {
        forecast.RequireSinglePlayWithOriginalHealth();
        // The predictor omits Judgment Thunder's custom Strength multiplier.
        if (forecast.Card.Owner.Creature.GetPowerAmount<StrengthPower>() != 0)
        {
            throw new ForecastUnavailable();
        }
        forecast.Attack(1);
    }
}
