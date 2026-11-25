using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Scaffolding.Content.Patches;
namespace CynoMod.Content.Powers;
[RegisterPower]
public sealed class LightningEfficiencyDexterityPower : TemporaryDexterityPower, IModPowerAssetOverrides
{
    public PowerAssetProfile AssetProfile => CynoTemporaryPowerAssets.For(this);
    public string? CustomIconPath => AssetProfile.IconPath;
    public string? CustomBigIconPath => AssetProfile.BigIconPath;
    public override AbstractModel OriginModel => ModelDb.Card<LightningEfficiency>();
}
