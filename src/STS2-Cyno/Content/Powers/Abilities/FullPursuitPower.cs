namespace CynoMod.Content.Powers;
[RegisterPower]
public sealed class FullPursuitPower : CynoPowerBase, ICynoTimingEffectListener
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public async Task AfterTimingEffect(PlayerChoiceContext context, CardPlay play, int timing, int? previousTiming, bool firstThisTurn)
    {
        if (play.GetPlayer()?.Creature != Owner) return;
        var selected = (await CardSelectCmd.FromHand(context, Owner.Player!,
            new CardSelectorPrefs(CardSelectorPrefs.ExhaustSelectionPrompt, 0, Amount), null, this)).ToArray();
        foreach (var card in selected) await CardCmd.Exhaust(context, card);
        await CardPileCmd.Draw(context, selected.Length, Owner.Player!);
    }
}
