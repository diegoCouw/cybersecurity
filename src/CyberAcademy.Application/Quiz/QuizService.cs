using CyberAcademy.Application.Abstractions;
using CyberAcademy.Application.Progress;
using CyberAcademy.Domain;

namespace CyberAcademy.Application.Quiz;

public sealed class QuizNotFoundException(string stepId) : Exception($"No quiz for step '{stepId}'.");

public sealed class QuizService(IQuizCatalog quizzes, ICatalogRepository catalog, IProgressRepository progress, IClock clock)
{
    public async Task<QuizView> GetQuizAsync(string stepId, CancellationToken ct = default)
    {
        var (step, quiz) = await ResolveAsync(stepId, ct);
        return new QuizView(
            step.Id, step.Title, quiz.PassPercent,
            quiz.Questions.Select(q => new QuizQuestionView(q.Id, q.Prompt, q.Options)).ToList());
    }

    /// <param name="answers">Chosen option index per question, in question order. Null means unanswered.</param>
    public async Task<QuizResult> SubmitAsync(string stepId, IReadOnlyList<int?> answers, CancellationToken ct = default)
    {
        var (step, quiz) = await ResolveAsync(stepId, ct);
        if (answers.Count != quiz.Questions.Count)
            throw new ArgumentException("Number of answers does not match the number of questions.", nameof(answers));

        var results = new List<QuizQuestionResult>();
        for (var i = 0; i < quiz.Questions.Count; i++)
        {
            var q = quiz.Questions[i];
            var chosen = answers[i];
            if (chosen is { } c && (c < 0 || c >= q.Options.Count))
                throw new ArgumentOutOfRangeException(nameof(answers), $"Answer {i} is not a valid option.");
            results.Add(new QuizQuestionResult(q.Id, q.Prompt, q.Options, chosen, q.CorrectIndex, chosen == q.CorrectIndex, q.Explanation));
        }

        var correct = results.Count(r => r.Correct);
        var score = (int)Math.Floor(100.0 * correct / quiz.Questions.Count);

        var now = clock.UtcNow;
        var current = await progress.GetAsync(step.Id, ct) ?? new UserProgress { StepId = step.Id };
        var best = Math.Max(current.Score ?? 0, score);
        var passed = best >= quiz.PassPercent;

        current.Score = best;
        current.Source = ProgressSource.Validated;
        current.StartedAt ??= now;
        if (passed)
        {
            current.Status = ProgressStatus.Completed;
            current.CompletedAt ??= now;
        }
        else if (current.Status != ProgressStatus.Completed)
        {
            current.Status = ProgressStatus.InProgress;
        }

        await progress.SaveAsync(current, ct);
        return new QuizResult(score, best, score >= quiz.PassPercent, correct, quiz.Questions.Count, results);
    }

    private async Task<(ModuleStep Step, QuizDefinition Quiz)> ResolveAsync(string stepId, CancellationToken ct)
    {
        var step = await catalog.GetStepAsync(stepId, ct) ?? throw new StepNotFoundException(stepId);
        if (step.Kind != StepKind.Quiz)
            throw new QuizNotFoundException(stepId);
        var quiz = quizzes.Find(stepId) ?? throw new QuizNotFoundException(stepId);
        return (step, quiz);
    }
}
