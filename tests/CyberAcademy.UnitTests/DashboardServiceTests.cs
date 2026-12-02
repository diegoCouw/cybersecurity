using CyberAcademy.Application.Agenda;
using CyberAcademy.Application.Dashboard;
using CyberAcademy.Domain;
using CyberAcademy.UnitTests.Fakes;
using Xunit;

namespace CyberAcademy.UnitTests;

public class DashboardServiceTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 2, 12, 0, 0, TimeSpan.Zero);

    private static List<Module> Modules() =>
    [
        new Module
        {
            Id = "m1", Title = "Module 1", Order = 1,
            Steps =
            [
                new ModuleStep { Id = "a", ModuleId = "m1", Order = 1, Kind = StepKind.External, Title = "A", Xp = 100, SkillIds = ["s1"], Certification = "SC-900" },
                new ModuleStep { Id = "q", ModuleId = "m1", Order = 2, Kind = StepKind.Quiz, Title = "Q", Xp = 100, SkillIds = ["s1", "s2"] },
            ],
        },
        new Module
        {
            Id = "m2", Title = "Module 2", Order = 2,
            Steps = [new ModuleStep { Id = "b", ModuleId = "m2", Order = 1, Kind = StepKind.External, Title = "B", Xp = 200, SkillIds = ["s2"] }],
        },
    ];

    private static DashboardService Create(FakeProgressRepository progress, params AgendaSession[] sessions) =>
        new(new FakeCatalogRepository(Modules()), progress,
            new FakeSkillCatalog([new Skill { Id = "s1", Name = "One" }, new Skill { Id = "s2", Name = "Two" }, new Skill { Id = "s3", Name = "Unused" }]),
            new AgendaService(new FakeAgendaSource(sessions), new FakeClock(Now)),
            new FakeClock(Now));

    [Fact]
    public async Task EmptyProgress_StartsAtLevelOne_AndRecommendsFirstStep()
    {
        var model = await Create(new FakeProgressRepository()).GetAsync();

        Assert.Equal(0, model.TotalXp);
        Assert.Equal(1, model.Level.Current.Level);
        Assert.Equal(0, model.CompletedModules);
        Assert.Equal(2, model.TotalModules);
        Assert.Equal("a", model.Recommended!.Step.Id);
        Assert.Equal(0, model.WeeklyStreak);
        Assert.Empty(model.Recent);
    }

    [Fact]
    public async Task ManualAndValidatedWork_AreRewardedDifferently()
    {
        var progress = new FakeProgressRepository();
        progress.Store["a"] = new UserProgress { StepId = "a", Status = ProgressStatus.Completed, Source = ProgressSource.Manual, CompletedAt = Now };
        progress.Store["q"] = new UserProgress { StepId = "q", Status = ProgressStatus.Completed, Source = ProgressSource.Validated, Score = 100, CompletedAt = Now.AddHours(1) };

        var model = await Create(progress).GetAsync();

        Assert.Equal(25 + 100, model.TotalXp);
        Assert.Equal(2, model.Level.Current.Level);
        Assert.Equal(1, model.CompletedModules);
        Assert.Equal(1, model.WeeklyStreak);
        Assert.Equal("Q", model.Recent[0].Title);
        Assert.Equal("b", model.Recommended!.Step.Id);
    }

    [Fact]
    public async Task InProgressStep_IsPreferredAsRecommendation()
    {
        var progress = new FakeProgressRepository();
        progress.Store["b"] = new UserProgress { StepId = "b", Status = ProgressStatus.InProgress };

        var model = await Create(progress).GetAsync();

        Assert.Equal("b", model.Recommended!.Step.Id);
        Assert.Contains("al mee bezig", model.Recommended.Reason);
    }

    [Fact]
    public async Task EverythingDone_HasNoRecommendation()
    {
        var progress = new FakeProgressRepository();
        foreach (var id in new[] { "a", "q", "b" })
            progress.Store[id] = new UserProgress { StepId = id, Status = ProgressStatus.Completed, Source = ProgressSource.Validated, CompletedAt = Now };

        var model = await Create(progress).GetAsync();

        Assert.Null(model.Recommended);
        Assert.Equal(2, model.CompletedModules);
    }

    [Fact]
    public async Task Skills_WithoutSteps_AreHidden_AndFractionsAreCorrect()
    {
        var progress = new FakeProgressRepository();
        progress.Store["a"] = new UserProgress { StepId = "a", Status = ProgressStatus.Completed };

        var model = await Create(progress).GetAsync();

        Assert.DoesNotContain(model.Skills, s => s.SkillId == "s3");
        var one = model.Skills.Single(s => s.SkillId == "s1");
        Assert.Equal(1, one.Completed);
        Assert.Equal(2, one.Total);
        Assert.Equal(0.5, one.Fraction);
    }

    [Fact]
    public async Task Certifications_ListStatusFromStepProgress()
    {
        var progress = new FakeProgressRepository();
        progress.Store["a"] = new UserProgress { StepId = "a", Status = ProgressStatus.InProgress };

        var cert = Assert.Single((await Create(progress).GetAsync()).Certifications);
        Assert.Equal("SC-900", cert.Code);
        Assert.Equal(ProgressStatus.InProgress, cert.Status);
    }

    [Fact]
    public async Task ModuleProgress_IsReported()
    {
        var progress = new FakeProgressRepository();
        progress.Store["a"] = new UserProgress { StepId = "a", Status = ProgressStatus.Completed };

        var m1 = (await Create(progress).GetAsync()).Modules.Single(m => m.ModuleId == "m1");
        Assert.Equal(1, m1.Completed);
        Assert.Equal(2, m1.Total);
        Assert.False(m1.IsComplete);
    }

    [Fact]
    public async Task WeeklyGoalAndNextSession_ComeFromTheAgenda()
    {
        var model = await Create(new FakeProgressRepository(),
            new AgendaSession("S01", 1, "M", "first", "", "", null, new DateOnly(2026, 12, 1), ""),
            new AgendaSession("S02", 1, "M", "second", "", "", null, null, "")).GetAsync();

        Assert.Equal(1, model.WeeklyGoal.DoneThisWeek);
        Assert.Equal("S02", model.NextSession!.Id);
    }
}
