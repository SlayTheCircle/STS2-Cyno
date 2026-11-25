namespace CynoMod.Content.Powers;
[RegisterPower]
public sealed class EndlessCyclePower : CynoPowerBase, ICynoTimingChangedListener
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public async Task AfterTimingChanged(PlayerChoiceContext context, Player player, int previous, int current, bool reset)
    {
        if (player.Creature == Owner && reset) await CardPileCmd.Draw(context, Amount, player);
    }
}
