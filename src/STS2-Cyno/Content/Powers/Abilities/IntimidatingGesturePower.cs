namespace CynoMod.Content.Powers;
[RegisterPower]
public sealed class IntimidatingGesturePower : CynoPowerBase, ICynoJusticeListener
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public async Task AfterJusticeEffect(PlayerChoiceContext context, CardPlay play)
    {
        if (play.GetPlayer()?.Creature == Owner) await CardPileCmd.Draw(context, Amount, Owner.Player!);
    }
}
