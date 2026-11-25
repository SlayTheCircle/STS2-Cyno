using System.Runtime.CompilerServices;
using Godot;
using MegaCrit.Sts2.Core.Nodes.Combat;
using STS2RitsuLib.Scaffolding.Visuals.StateMachine;
using STS2RitsuLib.Scaffolding.Visuals.StateMachine.Backends;

namespace CynoMod.Content.Visuals;

internal static class CynoCombatVisuals
{
    private static readonly ConditionalWeakTable<Node, CynoAnimationGraph> Graphs = new();
    public static ModAnimStateMachine Create(Node visualsRoot)
    {
        if (Graphs.TryGetValue(visualsRoot, out var existing)) return existing.Machine;
        var creature = (visualsRoot.GetParent() as NCreature)?.Entity
            ?? throw new InvalidOperationException("Combat visuals require an NCreature owner.");
        var player = visualsRoot.GetNode<AnimationPlayer>("Visuals/Rig/AnimationPlayer");
        var backend = new GodotAnimationPlayerBackend(player);
        var graph = new CynoAnimationGraph(backend, creature);
        Graphs.Add(visualsRoot, graph);
        var tree = visualsRoot.GetTree();
        tree.ProcessFrame += graph.RefreshIdle;
        visualsRoot.TreeExiting += () =>
        {
            tree.ProcessFrame -= graph.RefreshIdle;
            graph.Machine.Dispose();
            backend.Dispose();
            Graphs.Remove(visualsRoot);
        };
        return graph.Machine;
    }
}
