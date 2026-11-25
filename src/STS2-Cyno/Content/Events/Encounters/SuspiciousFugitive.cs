using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Models.Acts;
using STS2RitsuLib.Scaffolding.Content;

namespace CynoMod.Content.Events;

[RegisterActEvent(typeof(Glory))]
public sealed class SuspiciousFugitive : CynoEventBase
{
    public override EventAssetProfile AssetProfile => new(
        InitialPortraitPath: "res://STS2-Cyno/images/events/SuspiciousFugitive.png");
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new HpLossVar(16), new DynamicVar("Upgrades", 2) };
    protected override IReadOnlyList<EventOption> GenerateInitialOptions()
    {

        return new[] {
            new EventOption(this, Ignore, InitialOptionKey("IGNORE"), HoverTipFactory.FromCard<MegaCrit.Sts2.Core.Models.Cards.Guilty>()),
            new EventOption(this, Help, InitialOptionKey("HELP")).ThatDoesDamage(DynamicVars.HpLoss.BaseValue) };

    }

    private async Task Ignore()
    {
        await CardPileCmd.AddCurseToDeck<MegaCrit.Sts2.Core.Models.Cards.Guilty>(Owner!);
        await RelicCmd.Obtain(MegaCrit.Sts2.Core.Factories.RelicFactory.PullNextRelicFromFront(Owner!, Rng).ToMutable(), Owner!);
        SetEventFinished(PageDescription("IGNORE"));
    }
    private async Task Help()
    {
        await Compat.CynoHpLoss.Lose(new ThrowingPlayerChoiceContext(), Owner!.Creature, DynamicVars.HpLoss.BaseValue);
        if (!Owner.Creature.IsDead) EventDeckChanges.UpgradeRandom(Owner, Rng, DynamicVars["Upgrades"].IntValue);
        SetEventFinished(PageDescription("HELP"));
    }

}
