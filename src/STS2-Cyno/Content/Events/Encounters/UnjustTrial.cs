using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Models.Acts;
using STS2RitsuLib.Scaffolding.Content;

namespace CynoMod.Content.Events;

[RegisterActEvent(typeof(Hive))]
public sealed class UnjustTrial : CynoEventBase
{
    public override EventAssetProfile AssetProfile => new(
        InitialPortraitPath: "res://STS2-Cyno/images/events/UnjustTrial.png");
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new GoldVar("Gold", 400) };
    protected override IReadOnlyList<EventOption> GenerateInitialOptions()
    {

        bool removable = Owner!.Deck.Cards.Any(card => !card.IsUpgraded && card.IsRemovable);
        return new[] {
            new EventOption(this, Participate, InitialOptionKey("PARTICIPATE")),
            new EventOption(this, removable ? Refuse : null, InitialOptionKey(removable ? "REFUSE" : "REFUSE_LOCKED")) };

    }

    private async Task Participate()
    {
        await PlayerCmd.GainGold(DynamicVars.Gold.BaseValue, Owner!);
        SetEventFinished(PageDescription("PARTICIPATE"));
    }
    private async Task Refuse()
    {
        var selected = (await CardSelectCmd.FromDeckForRemoval(Owner!,
            new CardSelectorPrefs(CardSelectorPrefs.RemoveSelectionPrompt, 1), card => !card.IsUpgraded)).ToList();
        if (selected.Count == 0) { SetEventState(InitialDescription, GenerateInitialOptions()); return; }
        await CardPileCmd.RemoveFromDeck(selected);
        SetEventFinished(PageDescription("REFUSE"));
    }

}
