using CyberAcademy.Domain;

namespace CyberAcademy.Application.Gamification;

/// <summary>
/// XP is derived from the current progress state, so it can never be farmed by toggling status.
/// Validated work earns full XP (scaled by score, minus a hint penalty). Manually registered
/// external progress earns only a fraction, so ticking boxes never beats doing the work.
/// </summary>
public static class XpCalculator
{
    public const double ManualFactor = 0.25;
    public const double HintPenaltyPerHint = 0.10;
    public const double MaxHintPenalty = 0.50;

    public static int XpFor(ModuleStep step, UserProgress? progress)
    {
        if (progress is not { Status: ProgressStatus.Completed } || step.Xp <= 0)
            return 0;

        if (progress.Source == ProgressSource.Manual)
            return (int)Math.Floor(step.Xp * ManualFactor);

        var score = Math.Clamp(progress.Score ?? 100, 0, 100) / 100.0;
        var penalty = Math.Min(MaxHintPenalty, Math.Max(0, progress.HintsUsed) * HintPenaltyPerHint);
        return (int)Math.Floor(step.Xp * score * (1.0 - penalty));
    }
}
