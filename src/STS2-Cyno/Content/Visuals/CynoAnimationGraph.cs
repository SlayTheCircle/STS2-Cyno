using STS2RitsuLib.Scaffolding.Visuals.StateMachine;

namespace CynoMod.Content.Visuals;

internal sealed class CynoAnimationGraph
{
    private readonly Creature _creature;
    private readonly ModAnimState _idle = new("idle", true);
    private readonly ModAnimState _possessed = new("possessed_idle", true);
    private readonly ModAnimState _dead = new("dead");
    private readonly ModAnimState _revive = new("revive");
    public ModAnimStateMachine Machine { get; }

    public CynoAnimationGraph(IAnimationBackend backend, Creature creature)
    {
        _creature = creature;
        Machine = new ModAnimStateMachine(backend);
        var attack = new ModAnimState("attack");
        var cast = new ModAnimState("cast");
        var hit = new ModAnimState("hit");
        var specialAttack = new ModAnimState("heavy");
        bool CanAct() => creature.IsAlive && Machine.Current != _dead && Machine.Current != _revive;
        bool SpecialAttack() => _isPossessed();
        Machine.AddAnyState("Attack", specialAttack, () => CanAct() && SpecialAttack());
        Machine.AddAnyState("Attack", attack, () => CanAct() && !SpecialAttack());
        Machine.AddAnyState("Cast", cast, CanAct);
        Machine.AddAnyState("Hit", hit, CanAct);
        Machine.AddAnyState("Dead", _dead, () => Machine.Current != _dead);
        Machine.AddAnyState("Revive", _revive, () => creature.IsAlive && Machine.Current == _dead);
        Machine.AnimationCompleted += state =>
        {
            if (Machine.Current == state && !state.IsLooping && state != _dead)
                Machine.Start(creature.IsAlive ? Idle() : _dead);
        };
        Machine.Start(creature.IsAlive ? Idle() : _dead);
    }
    private bool _isPossessed() => _creature.HasPower<Powers.PossessedTurnPower>();
    private ModAnimState Idle() => _isPossessed() ? _possessed : _idle;
    public void RefreshIdle()
    {
        if ((Machine.Current == _idle || Machine.Current == _possessed) && Machine.Current != Idle())
            Machine.Start(Idle());
    }
}
