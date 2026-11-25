using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Timeline.Scaffolding;

namespace CynoMod.Content.Timeline;

public sealed class Cyno2Epoch : CardUnlockEpochTemplate
{
    public override string Id => "STS2_CYNO_EPOCH_2";
    public override string StoryId => "Cyno";
    public override EpochAssetProfile AssetProfile => new(
        PackedPortraitPath: "res://STS2-Cyno/images/timeline/sts2_cyno_epoch_2_thumb.png",
        BigPortraitPath: "res://images/timeline/epoch_portraits/sts2_cyno_epoch_2.png");
    protected override IEnumerable<Type> CardTypes => new[] { typeof(Cards.DesertTrails), typeof(Cards.ThunderMethods), typeof(Cards.GradualProgress) };
}
