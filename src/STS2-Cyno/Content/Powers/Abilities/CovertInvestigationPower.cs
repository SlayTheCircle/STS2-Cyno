namespace CynoMod.Content.Powers;
[RegisterPower]
public sealed class CovertInvestigationPower : CynoPowerBase, ICynoJusticeListener
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    private sealed class Rule { public int Every; public int Gain; public int Progress; }
    private List<Rule> _rules = new();
    protected override void DeepCloneFields()
    {
        base.DeepCloneFields();
        _rules = _rules.Select(r => new Rule { Every = r.Every, Gain = r.Gain, Progress = r.Progress }).ToList();
    }
    public void AddRule(int every, int gain) => _rules.Add(new Rule { Every = every, Gain = gain });
    public async Task AfterJusticeEffect(PlayerChoiceContext context, CardPlay play)
    {
        if (play.GetPlayer()?.Creature != Owner) return;
        int gain = 0;
        foreach (var rule in _rules)
        {
            rule.Progress++;
            if (rule.Progress < rule.Every) continue;
            rule.Progress -= rule.Every; gain += rule.Gain;
        }
        if (gain > 0) await PowerCmd.Apply<PossessionPower>(context, Owner, gain, Owner, null);
    }
}
