using HarmonyLib;
using MegaCrit.Sts2.Core.Hooks;
namespace CynoMod.Content.Mechanics;
[HarmonyPatch(typeof(Hook), nameof(Hook.BeforeCardPlayed))]
internal static class TimingSnapshotPatch
{
    private static void Prefix(CardPlay cardPlay) => TimingSnapshots.For(cardPlay);
}
