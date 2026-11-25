namespace CynoMod.Content.Powers;
[RegisterPower]
public sealed class ConvictionAftershockPower : CynoPowerBase
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    private decimal _lost;
    public override async Task AfterPowerAmountChanged(PlayerChoiceContext context, PowerModel power, decimal amount, Creature? applier, CardModel? source)
    {
        if (power is not StrengthPower || power.Owner != Owner || amount >= 0) return;
        _lost -= amount;
        int gain = (int)(_lost / 3);
        _lost -= gain * 3;
        if (gain > 0) await PowerCmd.Apply<StrengthPower>(context, Owner, gain * Amount, Owner, null);
    }
}
