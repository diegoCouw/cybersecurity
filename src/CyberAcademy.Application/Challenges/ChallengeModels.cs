namespace CyberAcademy.Application.Challenges;

/// <summary>
/// A hands-on challenge. The flag is stored only as a SHA-256 hash, so the catalogue never contains the answer.
/// Hints are ordered from vague to concrete; each revealed hint costs XP (see XpCalculator).
/// </summary>
public sealed record ChallengeDefinition(
    string StepId,
    string Scenario,
    string Objective,
    string? LabUrl,
    string FlagSha256,
    IReadOnlyList<string> Hints,
    string? Instructions = null);

public sealed record ChallengeView(
    string StepId,
    string Title,
    string Scenario,
    string Objective,
    string? LabUrl,
    int TotalHints,
    IReadOnlyList<string> RevealedHints,
    bool Completed,
    int HintsUsed,
    string? Instructions = null);

public sealed record FlagResult(bool Correct, bool AlreadyCompleted);

public interface IChallengeCatalog
{
    ChallengeDefinition? Find(string stepId);
}
