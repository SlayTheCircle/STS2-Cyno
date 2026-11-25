using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Models.Acts;
using STS2RitsuLib.Scaffolding.Content;

namespace CynoMod.Content.Events;

[RegisterActEvent(typeof(Overgrowth))]
[RegisterActEvent(typeof(Underdocks))]
public sealed class MysteriousTome : CynoEventBase
{
    public override EventAssetProfile AssetProfile => new(
        InitialPortraitPath: "res://STS2-Cyno/images/events/MysteriousTome.png");
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DynamicVar("RemoveOne", 1), new DynamicVar("RemoveTwo", 2), new DynamicVar("RemoveThree", 3) };
    protected override IReadOnlyList<EventOption> GenerateInitialOptions()
    {

        bool removable = Owner!.Deck.Cards.Any(card => card.IsRemovable);
        bool downgrade = Owner.Deck.Cards.Any(card => card.IsUpgraded);
        var starter = Owner.Relics.FirstOrDefault(relic => relic.Rarity == RelicRarity.Starter);
        return new[] {
            new EventOption(this, Refuse, InitialOptionKey("REFUSE")),
            new EventOption(this, removable && downgrade ? Browse : null, InitialOptionKey(removable && downgrade ? "BROWSE" : "BROWSE_LOCKED")),
            new EventOption(this, removable ? Observe : null, InitialOptionKey(removable ? "OBSERVE" : "OBSERVE_LOCKED")),
            new EventOption(this, removable && starter is not null ? ReadAll : null, InitialOptionKey(removable && starter is not null ? "READ" : "READ_LOCKED"),
                starter is null ? Array.Empty<IHoverTip>() : HoverTipFactory.FromRelic(starter)) };

    }

    private async Task Refuse()
    {
        foreach (var card in await CardSelectCmd.FromDeckForUpgrade(Owner!,
            new CardSelectorPrefs(CardSelectorPrefs.UpgradeSelectionPrompt, 1))) CardCmd.Upgrade(card);
        SetEventFinished(PageDescription("REFUSE"));
    }
    private async Task<List<CardModel>> SelectRemoval(int count)
        => (await CardSelectCmd.FromDeckForRemoval(Owner!, new CardSelectorPrefs(CardSelectorPrefs.RemoveSelectionPrompt, count))).ToList();
    private async Task Browse()
    {
        if (!Owner!.Deck.Cards.Any(card => card.IsUpgraded)) { SetEventState(InitialDescription, GenerateInitialOptions()); return; }
        EventDeckChanges.DowngradeRandom(Owner, Rng);
        var selected = await SelectRemoval(DynamicVars["RemoveOne"].IntValue);
        if (selected.Count == 0) { SetEventState(InitialDescription, GenerateInitialOptions()); return; }
        await CardPileCmd.RemoveFromDeck(selected);
        SetEventFinished(PageDescription("BROWSE"));
    }
    private async Task Observe()
    {
        var selected = await SelectRemoval(DynamicVars["RemoveTwo"].IntValue);
        if (selected.Count == 0) { SetEventState(InitialDescription, GenerateInitialOptions()); return; }
        await PlayerCmd.LoseGold(Owner!.Gold, Owner);
        await CardPileCmd.RemoveFromDeck(selected);
        SetEventFinished(PageDescription("OBSERVE"));
    }
    private async Task ReadAll()
    {
        var starter = Owner!.Relics.FirstOrDefault(relic => relic.Rarity == RelicRarity.Starter);
        if (starter is null) { SetEventState(InitialDescription, GenerateInitialOptions()); return; }
        var selected = await SelectRemoval(DynamicVars["RemoveThree"].IntValue);
        if (selected.Count == 0) { SetEventState(InitialDescription, GenerateInitialOptions()); return; }
        await RelicCmd.Remove(starter);
        await CardPileCmd.RemoveFromDeck(selected);
        SetEventFinished(PageDescription("READ"));
    }

}
