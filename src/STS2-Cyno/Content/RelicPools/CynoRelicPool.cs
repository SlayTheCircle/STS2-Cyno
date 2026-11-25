using CynoMod.Content.Visuals;
using Godot;
using STS2RitsuLib.Scaffolding.Content;

namespace CynoMod.Content.RelicPools;

/// <summary>遗物池(TypeList 模式):成员由 [RegisterRelic(typeof(CynoRelicPool))] 特性聚合。</summary>
public sealed class CynoRelicPool : TypeListRelicPoolModel
{
    public override string EnergyColorName => CynoTheme.EnergyColorName;

    public override Color LabOutlineColor => CynoTheme.Primary;
}
