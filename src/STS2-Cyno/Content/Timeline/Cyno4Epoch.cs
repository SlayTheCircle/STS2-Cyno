using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Timeline.Scaffolding;

namespace CynoMod.Content.Timeline;

public sealed class Cyno4Epoch : PotionUnlockEpochTemplate
{
    public override string Id => "STS2_CYNO_EPOCH_4";
    public override string StoryId => "Cyno";
    public override EpochAssetProfile AssetProfile => new(
        PackedPortraitPath: "res://STS2-Cyno/images/timeline/sts2_cyno_epoch_4_thumb.png",
        BigPortraitPath: "res://images/timeline/epoch_portraits/sts2_cyno_epoch_4.png");
    internal static readonly IReadOnlyList<Type> UnlockTypes = Array.AsReadOnly(new[] { typeof(Potions.LicoriceJuice), typeof(Potions.InvokationFanta), typeof(Potions.DocumentInk) });
    protected override IEnumerable<Type> PotionTypes => UnlockTypes;
}
