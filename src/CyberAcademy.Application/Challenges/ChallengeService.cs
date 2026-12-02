using System.Security.Cryptography;
using System.Text;
using CyberAcademy.Application.Abstractions;
using CyberAcademy.Application.Progress;
using CyberAcademy.Domain;

namespace CyberAcademy.Application.Challenges;

public sealed class ChallengeNotFoundException(string stepId) : Exception($"No challenge for step '{stepId}'.");

public sealed class ChallengeService(IChallengeCatalog challenges, ICatalogRepository catalog, IProgressRepository progress, IClock clock)
{
    public const int MaxFlagLength = 200;

    public async Task<ChallengeView> GetAsync(string stepId, CancellationToken ct = default)
    {
        var (step, challenge) = await ResolveAsync(stepId, ct);
        var current = await progress.GetAsync(step.Id, ct);
        return ToView(step, challenge, current);
    }

    /// <summary>Reveals the next hint. Once the challenge is completed, hints stay readable but no longer change the XP.</summary>
    public async Task<ChallengeView> RevealNextHintAsync(string stepId, CancellationToken ct = default)
    {
        var (step, challenge) = await ResolveAsync(stepId, ct);
        var current = await progress.GetAsync(step.Id, ct) ?? new UserProgress { StepId = step.Id };
        var completed = current.Status == ProgressStatus.Completed;

        if (!completed && current.HintsUsed < challenge.Hints.Count)
        {
            current.HintsUsed++;
            current.Source = ProgressSource.Validated;
            current.StartedAt ??= clock.UtcNow;
            if (current.Status == ProgressStatus.NotStarted) current.Status = ProgressStatus.InProgress;
            await progress.SaveAsync(current, ct);
        }
        return ToView(step, challenge, current);
    }

    public async Task<FlagResult> SubmitFlagAsync(string stepId, string? flag, CancellationToken ct = default)
    {
        var (step, challenge) = await ResolveAsync(stepId, ct);
        var current = await progress.GetAsync(step.Id, ct) ?? new UserProgress { StepId = step.Id };

        if (current.Status == ProgressStatus.Completed)
            return new FlagResult(Matches(challenge, flag), AlreadyCompleted: true);

        if (!Matches(challenge, flag))
            return new FlagResult(false, false);

        var now = clock.UtcNow;
        current.Status = ProgressStatus.Completed;
        current.Source = ProgressSource.Validated;
        current.Score = 100;
        current.StartedAt ??= now;
        current.CompletedAt = now;
        await progress.SaveAsync(current, ct);
        return new FlagResult(true, false);
    }

    /// <summary>Hashes a flag the same way the catalogue does: SHA-256 over the trimmed UTF-8 text, lowercase hex.</summary>
    public static string HashFlag(string flag) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(flag.Trim()))).ToLowerInvariant();

    private static bool Matches(ChallengeDefinition challenge, string? flag)
    {
        if (string.IsNullOrWhiteSpace(flag) || flag.Length > MaxFlagLength) return false;
        var actual = Encoding.ASCII.GetBytes(HashFlag(flag));
        var expected = Encoding.ASCII.GetBytes(challenge.FlagSha256);
        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }

    private static ChallengeView ToView(ModuleStep step, ChallengeDefinition challenge, UserProgress? current)
    {
        var completed = current?.Status == ProgressStatus.Completed;
        var used = Math.Clamp(current?.HintsUsed ?? 0, 0, challenge.Hints.Count);
        return new ChallengeView(
            step.Id, step.Title, challenge.Scenario, challenge.Objective, challenge.LabUrl,
            challenge.Hints.Count, challenge.Hints.Take(used).ToList(), completed, used, challenge.Instructions);
    }

    private async Task<(ModuleStep Step, ChallengeDefinition Challenge)> ResolveAsync(string stepId, CancellationToken ct)
    {
        var step = await catalog.GetStepAsync(stepId, ct) ?? throw new StepNotFoundException(stepId);
        if (step.Kind is not (StepKind.Lab or StepKind.Challenge))
            throw new ChallengeNotFoundException(stepId);
        var challenge = challenges.Find(stepId) ?? throw new ChallengeNotFoundException(stepId);
        return (step, challenge);
    }
}
