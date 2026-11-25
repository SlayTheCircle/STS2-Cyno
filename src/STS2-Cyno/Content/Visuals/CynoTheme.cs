using Godot;

namespace CynoMod.Content.Visuals;

internal static class CynoTheme
{
    public const string EnergyColorName = "cyno";
    public const string BigEnergyIconPath = "res://STS2-Cyno/images/energy/cyno_energy_big.png";
    public const string TextEnergyIconPath = "res://STS2-Cyno/images/energy/cyno_energy_text.png";
    public static Color Primary => new("A886E8");
    public static Color Outline => new("36204D");
    public static Color Ink => new("7049A9");
    public static Material FrameMaterial => _frameMaterial ??= ResourceLoader.Load<ShaderMaterial>("res://STS2-Cyno/materials/cards/cyno_frame.tres");
    private static Material? _frameMaterial;
}
