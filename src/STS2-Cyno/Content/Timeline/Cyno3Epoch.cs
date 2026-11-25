using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Timeline.Scaffolding;

namespace CynoMod.Content.Timeline;

public sealed class Cyno3Epoch : RelicUnlockEpochTemplate
{
    public override string Id => "STS2_CYNO_EPOCH_3";
    public override string StoryId => "Cyno";
    public override EpochAssetProfile AssetProfile => new(
        PackedPortraitPath: "res://STS2-Cyno/images/timeline/sts2_cyno_epoch_3_thumb.png",
        BigPortraitPath: "res://images/timeline/epoch_portraits/sts2_cyno_epoch_3.png");
    protected override IEnumerable<Type> RelicTypes => new[] { typeof(Relics.SecretTomeBox), typeof(Relics.Briefcase), typeof(Relics.SpiritFragment) };
}
