using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Timeline.Scaffolding;

namespace CynoMod.Content.Timeline;

public sealed class Cyno1Epoch : CharacterUnlockEpochTemplate<Characters.Cyno>
{
    public override string Id => "STS2_CYNO_EPOCH_1";
    public override string StoryId => "Cyno";
    public override EpochAssetProfile AssetProfile => new(
        PackedPortraitPath: "res://STS2-Cyno/images/timeline/sts2_cyno_epoch_1_thumb.png",
        BigPortraitPath: "res://images/timeline/epoch_portraits/sts2_cyno_epoch_1.png");
    protected override IEnumerable<Type> ExpansionEpochTypes => new[] { typeof(Cyno2Epoch), typeof(Cyno3Epoch), typeof(Cyno4Epoch) };
}
