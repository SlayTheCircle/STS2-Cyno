namespace CynoMod.Content.Powers;
[RegisterPower]
public sealed class AngerPenaltyPower : CynoPowerBase
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    private bool _activated;
    public int EnergyPenalty { get; set; }
    public override async Task BeforeHandDraw(Player player, PlayerChoiceContext context, ICombatState combat)
    {
        if (player.Creature != Owner || !Owner.HasPower<PossessedTurnPower>()) return;
        _activated = true;
        await PowerCmd.Apply<AngerPenaltyStrengthPower>(context, Owner, Amount, Owner, null);
    }
    public override async Task AfterPlayerTurnStartLate(PlayerChoiceContext context, Player player)
    {
        if (player.Creature != Owner || !_activated) return;
        // Charge after the extra turn's +1 Energy, including stacked penalties.
        await PlayerCmd.LoseEnergy(EnergyPenalty, player);
        await PowerCmd.Remove(this);
    }
}
