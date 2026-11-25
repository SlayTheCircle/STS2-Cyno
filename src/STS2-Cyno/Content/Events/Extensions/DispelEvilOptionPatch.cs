using HarmonyLib;
using MegaCrit.Sts2.Core.Events;

namespace CynoMod.Content.Events;

[HarmonyPatch(typeof(EventModel), "GenerateInitialOptionsWrapper")]
internal static class DispelEvilOptionPatch
{
    private static void Postfix(EventModel __instance, ref IReadOnlyList<EventOption> __result)
    {
        if (!VanillaEventCompletion.IsAvailable || __instance is not MegaCrit.Sts2.Core.Models.Events.ThisOrThat
            || __instance.Owner?.Character is not Characters.Cyno) return;
        __result = __result.Append(new EventOption(__instance, () => Dispel(__instance),
            "THIS_OR_THAT.pages.INITIAL.options.CYNO_DISPEL").ThatDoesDamage(6)).ToArray();
    }
    private static async Task Dispel(EventModel evt)
    {
        var player = evt.Owner!;
        await Compat.CynoHpLoss.Lose(new ThrowingPlayerChoiceContext(), player.Creature, 6);
        if (!player.Creature.IsDead) await RelicCmd.Obtain(
            MegaCrit.Sts2.Core.Factories.RelicFactory.PullNextRelicFromFront(player, RelicRarity.Common).ToMutable(), player);
        VanillaEventCompletion.Finish(evt, "THIS_OR_THAT.pages.CYNO_DISPEL.description");
    }
}
