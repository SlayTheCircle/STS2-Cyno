using HarmonyLib;
using MegaCrit.Sts2.Core.Hooks;

namespace CynoMod.Content.Mechanics;

[HarmonyPatch(typeof(Hook), nameof(Hook.BeforeCombatStart))]
internal static class TimingLifecyclePatch
{
    private static void Postfix(IRunState runState, ICombatState? combatState, ref Task __result)
        => __result = Initialize(__result, runState, combatState);
    private static async Task Initialize(Task original, IRunState run, ICombatState? combat)
    {
        await original;
        if (combat is null) return;
        foreach (Player player in run.Players.Where(p => p.Character is Characters.Cyno))
            if (!player.Creature.HasPower<TimingPower>())
                await PowerCmd.Apply<TimingPower>(new ThrowingPlayerChoiceContext(), player.Creature, 1, player.Creature, null);
    }
}
