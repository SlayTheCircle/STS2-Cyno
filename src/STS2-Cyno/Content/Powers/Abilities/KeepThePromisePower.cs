namespace CynoMod.Content.Powers;
[RegisterPower]
public sealed class KeepThePromisePower : CynoPowerBase, ICynoTimingEffectListener
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public async Task AfterTimingEffect(PlayerChoiceContext context, CardPlay play, int timing, int? previousTiming, bool firstThisTurn)
    {
        if (play.GetPlayer()?.Creature != Owner) return;
        await CardPileCmd.Draw(context, Amount, Owner.Player!);
        await CardCmd.Discard(context, await CardSelectCmd.FromHandForDiscard(context, Owner.Player!,
            new CardSelectorPrefs(CardSelectorPrefs.DiscardSelectionPrompt, Amount), null, this));
    }
}
