namespace CynoMod.Content.Powers;
[RegisterPower]
public sealed class TimingNextTurnPower : CynoPowerBase
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override async Task BeforeHandDraw(Player player, PlayerChoiceContext context, ICombatState combat)
    {
        if (player.Creature != Owner) return;
        if (Owner.GetPower<TimingPower>() is { } timing) await timing.Set(context, 4);
        await PowerCmd.Remove(this);
    }
}
