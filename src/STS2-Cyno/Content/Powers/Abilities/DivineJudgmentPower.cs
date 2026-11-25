namespace CynoMod.Content.Powers;
[RegisterPower]
public sealed class DivineJudgmentPower : CynoPowerBase, ICynoTimingChangedListener
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    private int _turn = -1;
    public async Task Check(PlayerChoiceContext context)
    {
        if (CynoTiming.Current(Owner.Player!) != 4 || _turn == Owner.Player!.PlayerCombatState!.TurnNumber) return;
        _turn = Owner.Player.PlayerCombatState.TurnNumber;
        await PlayerCmd.GainEnergy(Amount, Owner.Player);
    }
    public Task AfterTimingChanged(PlayerChoiceContext context, Player player, int previous, int current, bool reset)
        => player.Creature == Owner ? Check(context) : Task.CompletedTask;
    public override Task AfterPlayerTurnStart(PlayerChoiceContext context, Player player)
        => player.Creature == Owner ? Check(context) : Task.CompletedTask;
}
