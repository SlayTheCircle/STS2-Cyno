namespace CynoMod.Content.Powers;
[RegisterPower]
public sealed class SpiritualPerceptionPower : CynoPowerBase, ICynoTimingEffectListener
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public async Task AfterTimingEffect(PlayerChoiceContext context, CardPlay play, int timing, int? previousTiming, bool firstThisTurn)
    {
        if (play.GetPlayer()?.Creature != Owner || !firstThisTurn) return;
        for (int i = 0; i < Amount; i++)
        {
            var copy = play.Card.CreateClone();
            copy.AddKeyword(CardKeyword.Ethereal);
            await CardPileCmd.AddGeneratedCardToCombat(copy, PileType.Hand, Owner.Player!);
        }
    }
}
