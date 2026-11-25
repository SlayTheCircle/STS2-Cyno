namespace CynoMod.Content.Mechanics;

/// <summary>Immutable pre-play conditions; a timing listener may change the live value.</summary>
public sealed record TimingSnapshot(int Value, bool Empowered);
