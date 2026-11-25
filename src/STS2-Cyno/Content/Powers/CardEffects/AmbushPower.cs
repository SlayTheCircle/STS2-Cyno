namespace CynoMod.Content.Powers;
[RegisterPower]
public sealed class AmbushPower : CynoPowerBase
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override async Task BeforeHandDraw(Player player, PlayerChoiceContext context, ICombatState combat)
    {
        if (player.Creature != Owner) return;
        await CreatureCmd.Damage(context, combat.HittableEnemies, Amount, ValueProp.Unpowered, Owner);
        await PowerCmd.Remove(this);
    }
}
