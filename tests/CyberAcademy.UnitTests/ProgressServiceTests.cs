using CyberAcademy.Application.Progress;
using CyberAcademy.Domain;
using CyberAcademy.UnitTests.Fakes;
using Xunit;

namespace CyberAcademy.UnitTests;

public class ProgressServiceTests
{
    private static readonly DateTimeOffset T0 = new(2026, 12, 2, 12, 0, 0, TimeSpan.Zero);

    private static (ProgressService Service, FakeProgressRepository Repo, FakeClock Clock) Create()
    {
        var repo = new FakeProgressRepository();
        var clock = new FakeClock(T0);
        return (new ProgressService(new FakeCatalogRepository(TestData.Modules()), repo, clock), repo, clock);
    }

    [Fact]
    public async Task Completed_SetsDatesAndManualSource()
    {
        var (service, _, _) = Create();
        var result = await service.SetManualStatusAsync("a", ProgressStatus.Completed);

        Assert.Equal(ProgressStatus.Completed, result.Status);
        Assert.Equal(T0, result.CompletedAt);
        Assert.Equal(T0, result.StartedAt);
        Assert.Equal(ProgressSource.Manual, result.Source);
    }

    [Fact]
    public async Task InProgress_ThenCompleted_KeepsOriginalStartDate()
    {
        var (service, _, clock) = Create();
        await service.SetManualStatusAsync("a", ProgressStatus.InProgress);
        clock.UtcNow = T0.AddDays(3);
        var result = await service.SetManualStatusAsync("a", ProgressStatus.Completed);

        Assert.Equal(T0, result.StartedAt);
        Assert.Equal(T0.AddDays(3), result.CompletedAt);
    }

    [Fact]
    public async Task NotStarted_ClearsDates()
    {
        var (service, _, _) = Create();
        await service.SetManualStatusAsync("a", ProgressStatus.Completed);
        var result = await service.SetManualStatusAsync("a", ProgressStatus.NotStarted);

        Assert.Null(result.StartedAt);
        Assert.Null(result.CompletedAt);
    }

    [Fact]
    public async Task UnknownStep_Throws()
    {
        var (service, _, _) = Create();
        await Assert.ThrowsAsync<StepNotFoundException>(() => service.SetManualStatusAsync("nope", ProgressStatus.Completed));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task BlankStepId_Throws(string id)
    {
        var (service, _, _) = Create();
        await Assert.ThrowsAsync<ArgumentException>(() => service.SetManualStatusAsync(id, ProgressStatus.Completed));
    }

    [Fact]
    public async Task InvalidStatus_Throws()
    {
        var (service, _, _) = Create();
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => service.SetManualStatusAsync("a", (ProgressStatus)99));
    }

    [Fact]
    public async Task TooLongNotes_Throw()
    {
        var (service, _, _) = Create();
        await Assert.ThrowsAsync<ArgumentException>(() => service.SetManualStatusAsync("a", ProgressStatus.InProgress, new string('x', 2001)));
    }

    [Fact]
    public async Task Notes_AreTrimmed_AndBlankNotesAreCleared()
    {
        var (service, _, _) = Create();
        var withNotes = await service.SetManualStatusAsync("a", ProgressStatus.InProgress, "  hello  ");
        Assert.Equal("hello", withNotes.Notes);

        var cleared = await service.SetManualStatusAsync("a", ProgressStatus.InProgress, "   ");
        Assert.Null(cleared.Notes);
    }

    [Fact]
    public async Task NullNotes_KeepExistingNotes()
    {
        var (service, _, _) = Create();
        await service.SetManualStatusAsync("a", ProgressStatus.InProgress, "keep me");
        var result = await service.SetManualStatusAsync("a", ProgressStatus.Completed);
        Assert.Equal("keep me", result.Notes);
    }
}
