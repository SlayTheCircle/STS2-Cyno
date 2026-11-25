namespace CynoMod.Content.Powers;
[RegisterPower]
public sealed class GradualProgressPower : CynoPowerBase, ICynoTimingEffectListener
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public async Task AfterTimingEffect(PlayerChoiceContext context, CardPlay play, int timing, int? previousTiming, bool firstThisTurn)
    {
        if (play.GetPlayer()?.Creature == Owner && previousTiming is { } previous && timing > previous) await CardPileCmd.Draw(context, Amount, Owner.Player!);
    }
}
