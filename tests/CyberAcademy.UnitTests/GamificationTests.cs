using CyberAcademy.Application.Gamification;
using CyberAcademy.Domain;
using Xunit;

namespace CyberAcademy.UnitTests;

public class XpCalculatorTests
{
    private static ModuleStep Step(int xp = 100) => new() { Id = "s", Xp = xp };

    private static UserProgress Done(ProgressSource source, int? score = null, int hints = 0) =>
        new() { StepId = "s", Status = ProgressStatus.Completed, Source = source, Score = score, HintsUsed = hints };

    [Fact]
    public void NoProgress_GivesNoXp() => Assert.Equal(0, XpCalculator.XpFor(Step(), null));

    [Theory]
    [InlineData(ProgressStatus.NotStarted)]
    [InlineData(ProgressStatus.InProgress)]
    public void Unfinished_GivesNoXp(ProgressStatus status) =>
        Assert.Equal(0, XpCalculator.XpFor(Step(), new UserProgress { StepId = "s", Status = status, Source = ProgressSource.Validated }));

    [Fact]
    public void ManualCompletion_GivesQuarterOfXp() =>
        Assert.Equal(25, XpCalculator.XpFor(Step(100), Done(ProgressSource.Manual)));

    [Fact]
    public void ManualCompletion_RoundsDown() =>
        Assert.Equal(6, XpCalculator.XpFor(Step(25), Done(ProgressSource.Manual)));

    [Fact]
    public void ValidatedCompletion_GivesFullXp_WhenNoScoreRecorded() =>
        Assert.Equal(100, XpCalculator.XpFor(Step(100), Done(ProgressSource.Validated)));

    [Fact]
    public void ValidatedCompletion_ScalesWithScore() =>
        Assert.Equal(80, XpCalculator.XpFor(Step(100), Done(ProgressSource.Validated, score: 80)));

    [Theory]
    [InlineData(1, 90)]
    [InlineData(3, 70)]
    [InlineData(5, 50)]
    [InlineData(20, 50)]
    public void Hints_ReduceXp_UpToHalf(int hints, int expected) =>
        Assert.Equal(expected, XpCalculator.XpFor(Step(100), Done(ProgressSource.Validated, hints: hints)));

    [Fact]
    public void ScoreOutsideRange_IsClamped()
    {
        Assert.Equal(100, XpCalculator.XpFor(Step(100), Done(ProgressSource.Validated, score: 500)));
        Assert.Equal(0, XpCalculator.XpFor(Step(100), Done(ProgressSource.Validated, score: -5)));
    }

    [Fact]
    public void ManualWork_NeverBeatsValidatedWork() =>
        Assert.True(XpCalculator.XpFor(Step(100), Done(ProgressSource.Manual)) < XpCalculator.XpFor(Step(100), Done(ProgressSource.Validated, score: 70, hints: 5)));

    [Fact]
    public void StepWithoutXp_GivesNothing() => Assert.Equal(0, XpCalculator.XpFor(Step(0), Done(ProgressSource.Validated)));
}

public class LevelCatalogTests
{
    [Theory]
    [InlineData(-10, 1)]
    [InlineData(0, 1)]
    [InlineData(99, 1)]
    [InlineData(100, 2)]
    [InlineData(299, 2)]
    [InlineData(300, 3)]
    [InlineData(1500, 6)]
    [InlineData(2200, 7)]
    [InlineData(99999, 7)]
    public void Level_IsDerivedFromTotalXp(int xp, int expectedLevel) =>
        Assert.Equal(expectedLevel, LevelCatalog.For(xp).Current.Level);

    [Fact]
    public void Progress_IsFractionTowardsNextLevel()
    {
        var info = LevelCatalog.For(50);
        Assert.Equal(2, info.Next!.Level);
        Assert.Equal(0.5, info.Progress, 3);
        Assert.Equal(50, info.XpIntoLevel);
        Assert.Equal(100, info.XpNeededForNext);
    }

    [Fact]
    public void TopLevel_HasNoNext_AndFullProgress()
    {
        var info = LevelCatalog.For(5000);
        Assert.Null(info.Next);
        Assert.Equal(1.0, info.Progress);
    }

    [Fact]
    public void Levels_AreOrdered_AndNamedLikeTheRequirements()
    {
        Assert.Equal(7, LevelCatalog.Default.Count);
        Assert.Equal("Cyber Beginner", LevelCatalog.Default[0].Name);
        Assert.Equal("Cybersecurity Expert", LevelCatalog.Default[^1].Name);
        Assert.True(LevelCatalog.Default.Zip(LevelCatalog.Default.Skip(1), (a, b) => a.MinXp < b.MinXp).All(x => x));
    }
}

public class StreakCalculatorTests
{
    private static DateOnly D(string s) => DateOnly.Parse(s);

    [Fact]
    public void WeekStart_IsMonday()
    {
        Assert.Equal(D("2026-11-30"), StreakCalculator.WeekStart(D("2026-12-02")));
        Assert.Equal(D("2026-11-30"), StreakCalculator.WeekStart(D("2026-12-06")));
        Assert.Equal(D("2026-12-07"), StreakCalculator.WeekStart(D("2026-12-07")));
    }

    [Fact]
    public void NoActivity_GivesZero() => Assert.Equal(0, StreakCalculator.CurrentWeeklyStreak([], D("2026-12-02")));

    [Fact]
    public void ConsecutiveWeeks_AreCounted() =>
        Assert.Equal(3, StreakCalculator.CurrentWeeklyStreak([D("2026-12-01"), D("2026-11-25"), D("2026-11-17")], D("2026-12-02")));

    [Fact]
    public void CurrentWeekWithoutActivity_DoesNotBreakStreakYet() =>
        Assert.Equal(2, StreakCalculator.CurrentWeeklyStreak([D("2026-11-25"), D("2026-11-17")], D("2026-12-02")));

    [Fact]
    public void MissedWeek_BreaksStreak() =>
        Assert.Equal(1, StreakCalculator.CurrentWeeklyStreak([D("2026-12-01"), D("2026-11-17")], D("2026-12-02")));

    [Fact]
    public void LastActivityTwoWeeksAgo_GivesZero() =>
        Assert.Equal(0, StreakCalculator.CurrentWeeklyStreak([D("2026-11-17")], D("2026-12-02")));

    [Fact]
    public void MultipleActivitiesInOneWeek_CountOnce() =>
        Assert.Equal(1, StreakCalculator.CurrentWeeklyStreak([D("2026-12-01"), D("2026-12-02"), D("2026-11-30")], D("2026-12-02")));
}
