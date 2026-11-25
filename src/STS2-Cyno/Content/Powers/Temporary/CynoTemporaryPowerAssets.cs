using STS2RitsuLib.Scaffolding.Content;
namespace CynoMod.Content.Powers;

/// <summary>Native Temporary families need the same explicit small/big icon override.</summary>
internal static class CynoTemporaryPowerAssets
{
    public static PowerAssetProfile For(PowerModel power)
    {
        string path = $"res://{ModEntry.ModId}/images/powers/{power.GetType().Name}.png";
        string? available = Godot.ResourceLoader.Exists(path) ? path : null;
        return new PowerAssetProfile(IconPath: available, BigIconPath: available);
    }
}
