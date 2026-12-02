using CyberAcademy.Application.Progress;
using CyberAcademy.Application.Quiz;
using CyberAcademy.Domain;
using CyberAcademy.UnitTests.Fakes;
using Xunit;

namespace CyberAcademy.UnitTests;

public class QuizServiceTests
{
    private static readonly DateTimeOffset T0 = new(2026, 12, 2, 12, 0, 0, TimeSpan.Zero);

    private static QuizDefinition Quiz() => new("quiz1", 70,
    [
        new QuizQuestion("q1", "One?", ["a", "b", "c"], 1, "because b", []),
        new QuizQuestion("q2", "Two?", ["a", "b"], 0, "because a", []),
        new QuizQuestion("q3", "Three?", ["a", "b"], 1, "because b again", []),
        new QuizQuestion("q4", "Four?", ["a", "b", "c", "d"], 3, "because d", []),
    ]);

    private static (QuizService Service, FakeProgressRepository Repo) Create()
    {
        var modules = TestData.Modules();
        modules[0].Steps.Add(new ModuleStep { Id = "quiz1", ModuleId = "m1", Order = 4, Kind = StepKind.Quiz, Platform = Platform.Academy, Title = "Quiz one", Xp = 100 });
        var repo = new FakeProgressRepository();
        return (new QuizService(new FakeQuizCatalog(Quiz()), new FakeCatalogRepository(modules), repo, new FakeClock(T0)), repo);
    }

    [Fact]
    public async Task QuizView_DoesNotExposeAnswersOrExplanations()
    {
        var (service, _) = Create();
        var view = await service.GetQuizAsync("quiz1");

        Assert.Equal(4, view.Questions.Count);
        var names = typeof(QuizQuestionView).GetProperties().Select(p => p.Name).ToList();
        Assert.DoesNotContain("CorrectIndex", names);
        Assert.DoesNotContain("Explanation", names);
        Assert.DoesNotContain("because", System.Text.Json.JsonSerializer.Serialize(view));
    }

    [Fact]
    public async Task AllCorrect_PassesAndStoresValidatedProgress()
    {
        var (service, repo) = Create();
        var result = await service.SubmitAsync("quiz1", [1, 0, 1, 3]);

        Assert.Equal(100, result.ScorePercent);
        Assert.True(result.Passed);
        var stored = repo.Store["quiz1"];
        Assert.Equal(ProgressStatus.Completed, stored.Status);
        Assert.Equal(ProgressSource.Validated, stored.Source);
        Assert.Equal(100, stored.Score);
        Assert.Equal(T0, stored.CompletedAt);
    }

    [Fact]
    public async Task BelowPassMark_LeavesStepInProgress()
    {
        var (service, repo) = Create();
        var result = await service.SubmitAsync("quiz1", [1, 1, 0, 0]);

        Assert.Equal(25, result.ScorePercent);
        Assert.False(result.Passed);
        Assert.Equal(ProgressStatus.InProgress, repo.Store["quiz1"].Status);
        Assert.Null(repo.Store["quiz1"].CompletedAt);
    }

    [Fact]
    public async Task ResultsRevealCorrectAnswersAndExplanations()
    {
        var (service, _) = Create();
        var result = await service.SubmitAsync("quiz1", [0, 0, 1, 3]);

        var first = result.Questions[0];
        Assert.False(first.Correct);
        Assert.Equal(1, first.CorrectIndex);
        Assert.Equal("because b", first.Explanation);
        Assert.Equal(3, result.Correct);
    }

    [Fact]
    public async Task UnansweredQuestions_CountAsWrong()
    {
        var (service, _) = Create();
        var result = await service.SubmitAsync("quiz1", [1, null, null, null]);
        Assert.Equal(1, result.Correct);
        Assert.Equal(25, result.ScorePercent);
    }

    [Fact]
    public async Task BestScoreIsKept_AndCompletedStaysCompleted()
    {
        var (service, repo) = Create();
        await service.SubmitAsync("quiz1", [1, 0, 1, 3]);
        var retry = await service.SubmitAsync("quiz1", [0, 1, 0, 0]);

        Assert.Equal(0, retry.ScorePercent);
        Assert.Equal(100, retry.BestScorePercent);
        Assert.Equal(ProgressStatus.Completed, repo.Store["quiz1"].Status);
        Assert.Equal(100, repo.Store["quiz1"].Score);
    }

    [Fact]
    public async Task WrongNumberOfAnswers_Throws()
    {
        var (service, _) = Create();
        await Assert.ThrowsAsync<ArgumentException>(() => service.SubmitAsync("quiz1", [1, 0]));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(99)]
    public async Task OutOfRangeAnswer_Throws(int bad)
    {
        var (service, _) = Create();
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => service.SubmitAsync("quiz1", [bad, 0, 0, 0]));
    }

    [Fact]
    public async Task UnknownStep_Throws()
    {
        var (service, _) = Create();
        await Assert.ThrowsAsync<StepNotFoundException>(() => service.GetQuizAsync("nope"));
    }

    [Fact]
    public async Task StepThatIsNotAQuiz_Throws()
    {
        var (service, _) = Create();
        await Assert.ThrowsAsync<QuizNotFoundException>(() => service.GetQuizAsync("a"));
    }
}
