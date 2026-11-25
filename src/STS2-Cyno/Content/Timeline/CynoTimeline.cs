using System.Reflection;
using HarmonyLib;
using STS2RitsuLib.Interop;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Timeline;
using STS2RitsuLib.Timeline;
using STS2RitsuLib.Unlocks;

namespace CynoMod.Content.Timeline;

internal sealed class CynoTimeline : IModTypeDiscoveryContributor
{
    public void Contribute(Harmony harmony, IReadOnlyDictionary<string, Assembly> assemblies, Type modType)
    {
        // Compound model IDs exist only after the built-in attribute registration pass.
        if (modType == typeof(CynoTimeline)) Register();
    }

    private static void Register()
    {
        var timeline = ModTimelineRegistry.For(ModEntry.ModId);
        timeline.RegisterStory<CynoStory>();
        timeline.RegisterStoryEpoch<CynoStory, Cyno1Epoch>();
        timeline.RegisterStoryEpoch<CynoStory, Cyno2Epoch>();
        timeline.RegisterStoryEpoch<CynoStory, Cyno3Epoch>();
        timeline.RegisterStoryEpoch<CynoStory, Cyno4Epoch>();
        ModTimelineLayoutRegistry.RegisterAutoTimelineSlotBeforeEraColumn(typeof(Cyno1Epoch), EpochEra.FarFuture0, ModEntry.ModId);
        ModTimelineLayoutRegistry.RegisterAutoTimelineSlotInEpochColumn(typeof(Cyno2Epoch), typeof(Cyno1Epoch), ModEntry.ModId);
        ModTimelineLayoutRegistry.RegisterAutoTimelineSlotInEpochColumn(typeof(Cyno3Epoch), typeof(Cyno1Epoch), ModEntry.ModId);
        ModTimelineLayoutRegistry.RegisterAutoTimelineSlotInEpochColumn(typeof(Cyno4Epoch), typeof(Cyno1Epoch), ModEntry.ModId);

        var unlocks = ModUnlockRegistry.For(ModEntry.ModId);
        unlocks.RequireEpoch<Characters.Cyno, Cyno1Epoch>();
        // The design names the unlock but does not specify a trigger. Use an already available character.
        unlocks.UnlockCharacterAfterRunAs(typeof(Ironclad), typeof(Cyno1Epoch));
        foreach (var type in new Cyno2Epoch().EnumerateUnlockCardTypes())
            unlocks.RequireEpoch(type, typeof(Cyno2Epoch));
        foreach (var type in new Cyno3Epoch().EnumerateUnlockRelicTypes())
            unlocks.RequireEpoch(type, typeof(Cyno3Epoch));
        foreach (var type in Cyno4Epoch.UnlockTypes)
            unlocks.RequireEpoch(type, typeof(Cyno4Epoch));
        unlocks.UnlockEpochAfterWinAs<Characters.Cyno, Cyno2Epoch>();
        unlocks.UnlockEpochAfterBossVictories<Characters.Cyno, Cyno3Epoch>(3);
        unlocks.UnlockEpochAfterAscensionOneWin<Characters.Cyno, Cyno4Epoch>();
    }
}
