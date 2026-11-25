using HarmonyLib;
using MegaCrit.Sts2.Core.Events;

namespace CynoMod.Content.Events;

[HarmonyPatch(typeof(EventModel), "GenerateInitialOptionsWrapper")]
internal static class FairTrialOptionPatch
{
    private static void Postfix(EventModel __instance, ref IReadOnlyList<EventOption> __result)
    {
        if (!VanillaEventCompletion.IsAvailable || __instance is not MegaCrit.Sts2.Core.Models.Events.Trial
            || __instance.Owner?.Character is not Characters.Cyno) return;
        __result = __result.Append(new EventOption(__instance, () => JudgeFairly(__instance),
            "TRIAL.pages.INITIAL.options.CYNO_FAIR")).ToArray();
    }
    private static async Task JudgeFairly(EventModel evt)
    {
        foreach (var card in await CardSelectCmd.FromDeckForUpgrade(evt.Owner!,
            new CardSelectorPrefs(CardSelectorPrefs.UpgradeSelectionPrompt, 2))) CardCmd.Upgrade(card);
        VanillaEventCompletion.Finish(evt, "TRIAL.pages.CYNO_FAIR.description");
    }
}
