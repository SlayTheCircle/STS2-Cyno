using CynoMod.Content.Visuals;
using Godot;
using STS2RitsuLib.Scaffolding.Content;

namespace CynoMod.Content.PotionPools;

/// <summary>药水池(TypeList 模式):成员由 [RegisterPotion(typeof(CynoPotionPool))] 特性聚合。</summary>
public sealed class CynoPotionPool : TypeListPotionPoolModel
{
    public override string EnergyColorName => CynoTheme.EnergyColorName;

    public override Color LabOutlineColor => CynoTheme.Primary;
}
