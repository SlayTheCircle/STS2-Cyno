namespace CynoMod.Content.Powers;
[RegisterPower]
public sealed class UnbrokenConsistencyPower : CynoPowerBase
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

}
