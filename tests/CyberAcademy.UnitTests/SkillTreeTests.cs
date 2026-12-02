using CyberAcademy.Application.Dashboard;
using CyberAcademy.Application.Skills;
using CyberAcademy.Domain;
using CyberAcademy.Infrastructure.Content;
using CyberAcademy.UnitTests.Fakes;
using Xunit;

namespace CyberAcademy.UnitTests;

public class SkillTreeTests
{
    private static readonly DateTimeOffset T0 = new(2026, 12, 2, 12, 0, 0, TimeSpan.Zero);

    private sealed class FakeGraph(Dictionary<string, string[]> requires) : ISkillGraph
    {
        public IReadOnlyList<string> RequiresOf(string skillId) => requires.GetValueOrDefault(skillId) ?? [];
    }

    private sealed class FakeAssessments : IAssessmentRepository
    {
        public Dictionary<string, SkillAssessment> Store { get; } = [];
        public Task<IReadOnlyDictionary<string, SkillAssessment>> GetAllAsync(CancellationToken ct = default) =>
            Task.FromResult<IReadOnlyDictionary<string, SkillAssessment>>(new Dictionary<string, SkillAssessment>(Store));
        public Task SaveAsync(SkillAssessment assessment, CancellationToken ct = default)
        {
            Store[assessment.SkillId] = assessment;
            return Task.CompletedTask;
        }
    }

    // base (no requirements) <- mid <- top ; "lonely" has no steps.
    private static (SkillTreeService Service, FakeProgressRepository Progress, FakeAssessments Assessments) Create()
    {
        var modules = new List<Module>
        {
            new()
            {
                Id = "m1", Title = "M1", Order = 1,
                Steps =
                [
                    new ModuleStep { Id = "b1", ModuleId = "m1", Order = 1, Kind = StepKind.External, Platform = Platform.TryHackMe, Title = "Base 1", Xp = 100, SkillIds = ["base"] },
                    new ModuleStep { Id = "b2", ModuleId = "m1", Order = 2, Kind = StepKind.External, Platform = Platform.TryHackMe, Title = "Base 2", Xp = 100, SkillIds = ["base"] },
                    new ModuleStep { Id = "m1s", ModuleId = "m1", Order = 3, Kind = StepKind.External, Platform = Platform.TryHackMe, Title = "Mid", Xp = 100, SkillIds = ["mid"] },
                    new ModuleStep { Id = "t1", ModuleId = "m1", Order = 4, Kind = StepKind.External, Platform = Platform.TryHackMe, Title = "Top", Xp = 100, SkillIds = ["top"] },
                ],
            },
        };
        var skills = new[]
        {
            new Skill { Id = "base", Name = "Base" }, new Skill { Id = "mid", Name = "Mid" },
            new Skill { Id = "top", Name = "Top" }, new Skill { Id = "lonely", Name = "Lonely" },
        };
        var graph = new FakeGraph(new() { ["mid"] = ["base"], ["top"] = ["mid"] });
        var progress = new FakeProgressRepository();
        var assessments = new FakeAssessments();
        var service = new SkillTreeService(new FakeCatalogRepository(modules), progress, new FakeSkillCatalog(skills), graph, assessments, new FakeClock(T0));
        return (service, progress, assessments);
    }

    private static void Complete(FakeProgressRepository repo, params string[] ids)
    {
        foreach (var id in ids)
            repo.Store[id] = new UserProgress { StepId = id, Status = ProgressStatus.Completed, CompletedAt = T0 };
    }

    private static SkillNode Node(SkillTreeModel tree, string id) => tree.Nodes.Single(n => n.Id == id);

    [Fact]
    public async Task Tiers_FollowTheLongestPrerequisiteChain()
    {
        var (service, _, _) = Create();
        var tree = await service.GetAsync();

        Assert.Equal(0, Node(tree, "base").Tier);
        Assert.Equal(1, Node(tree, "mid").Tier);
        Assert.Equal(2, Node(tree, "top").Tier);
        Assert.Equal(0, Node(tree, "lonely").Tier);
    }

    [Fact]
    public async Task NothingDone_RootsAreAvailable_AndDependentsAreLocked()
    {
        var (service, _, _) = Create();
        var tree = await service.GetAsync();

        Assert.Equal(SkillStatus.Available, Node(tree, "base").Status);
        Assert.Equal(SkillStatus.Locked, Node(tree, "mid").Status);
        Assert.Equal(["Base"], Node(tree, "mid").MissingPrerequisites.Select(r => r.Name));
        Assert.Equal(SkillStatus.Locked, Node(tree, "top").Status);
        Assert.Equal(SkillStatus.Available, Node(tree, "lonely").Status);
        Assert.Equal(0, Node(tree, "lonely").StepCount);
    }

    [Fact]
    public async Task PartialProgress_IsInProgress_AndFullIsMastered()
    {
        var (service, repo, _) = Create();
        Complete(repo, "b1");
        var half = await service.GetAsync();
        Assert.Equal(SkillStatus.InProgress, Node(half, "base").Status);
        Assert.Equal(0.5, Node(half, "base").Mastery, 3);

        Complete(repo, "b2");
        var full = await service.GetAsync();
        Assert.Equal(SkillStatus.Mastered, Node(full, "base").Status);
        Assert.Equal(1.0, Node(full, "base").Mastery, 3);
    }

    [Fact]
    public async Task PrerequisiteAtHalf_UnlocksTheNextSkill()
    {
        var (service, repo, _) = Create();
        Complete(repo, "b1"); // base at 50%
        var tree = await service.GetAsync();

        Assert.Equal(SkillStatus.Available, Node(tree, "mid").Status);
        Assert.Empty(Node(tree, "mid").MissingPrerequisites);
        Assert.Equal(SkillStatus.Locked, Node(tree, "top").Status);
    }

    [Fact]
    public async Task SkillWithProgress_StaysInProgress_EvenIfPrerequisitesAreMissing()
    {
        var (service, repo, _) = Create();
        Complete(repo, "t1");
        var tree = await service.GetAsync();

        Assert.Equal(SkillStatus.Mastered, Node(tree, "top").Status);
        Assert.NotEmpty(Node(tree, "top").MissingPrerequisites);
    }

    [Fact]
    public void Mastery_WeighsStepsByXp()
    {
        var steps = new List<ModuleStep>
        {
            new() { Id = "big", Xp = 300, SkillIds = ["s"] },
            new() { Id = "small", Xp = 100, SkillIds = ["s"] },
        };
        var done = new Dictionary<string, UserProgress> { ["big"] = new() { StepId = "big", Status = ProgressStatus.Completed } };

        Assert.Equal(0.75, SkillTreeService.Mastery("s", steps, done), 3);
        Assert.Equal(0, SkillTreeService.Mastery("unknown", steps, done));
    }

    [Fact]
    public async Task SelfAssessment_IsStored_AndShownOnTheNode()
    {
        var (service, _, assessments) = Create();
        await service.SetSelfAssessmentAsync("mid", 2);
        await service.SetSelfAssessmentAsync("mid", 3);

        Assert.Equal(3, assessments.Store["mid"].Level);
        Assert.Equal(T0, assessments.Store["mid"].UpdatedAt);
        Assert.Equal(3, Node(await service.GetAsync(), "mid").SelfLevel);
        Assert.Equal(0, Node(await service.GetAsync(), "base").SelfLevel);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(4)]
    public async Task SelfAssessment_RejectsLevelsOutsideZeroToThree(int level)
    {
        var (service, assessments, _) = (Create().Service, Create().Assessments, 0);
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => service.SetSelfAssessmentAsync("base", level));
        Assert.Empty(assessments.Store);
    }

    [Fact]
    public async Task SelfAssessment_RejectsUnknownSkill()
    {
        var (service, _, assessments) = Create();
        await Assert.ThrowsAsync<SkillNotFoundException>(() => service.SetSelfAssessmentAsync("nope", 1));
        Assert.Empty(assessments.Store);
    }
}

public class RecommendationEngineTests
{
    private static SkillNode Node(string id, SkillStatus status, int self = 0, params string[] missing) =>
        new(id, id.ToUpperInvariant(), 0, [], missing.Select(m => new SkillRef(m, m.ToUpperInvariant())).ToList(), 1, 0, self, status);

    private static ModuleStep Step(string id, string module, int order, params string[] skills) =>
        new() { Id = id, ModuleId = module, Order = order, Kind = StepKind.External, Platform = Platform.TryHackMe, Title = id, SkillIds = [.. skills] };

    private static readonly List<Module> Modules =
    [
        new() { Id = "m1", Title = "Module 1", Order = 1 },
        new() { Id = "m2", Title = "Module 2", Order = 2 },
    ];

    private static IReadOnlyDictionary<string, SkillNode> Nodes(params SkillNode[] nodes) => nodes.ToDictionary(n => n.Id);

    [Fact]
    public void FinishesWorkInProgress_First()
    {
        var steps = new List<ModuleStep> { Step("a", "m1", 1, "x"), Step("b", "m1", 2, "y") };
        var status = new Dictionary<string, ProgressStatus> { ["b"] = ProgressStatus.InProgress };

        var rec = RecommendationEngine.Recommend(Modules, steps, s => status.GetValueOrDefault(s.Id), Nodes(Node("x", SkillStatus.Available, 0), Node("y", SkillStatus.Available, 3)));

        Assert.Equal("b", rec!.Step.Id);
    }

    [Fact]
    public void StaysInTheEarliestModuleWithOpenSteps()
    {
        var steps = new List<ModuleStep> { Step("a", "m1", 1, "x"), Step("b", "m2", 1, "y") };
        var rec = RecommendationEngine.Recommend(Modules, steps, _ => ProgressStatus.NotStarted,
            Nodes(Node("x", SkillStatus.Available, 3), Node("y", SkillStatus.Available, 0)));

        Assert.Equal("a", rec!.Step.Id);
    }

    [Fact]
    public void PrefersTheSkillTheLearnerRatedLowest()
    {
        var steps = new List<ModuleStep> { Step("a", "m1", 1, "x"), Step("b", "m1", 2, "y") };
        var rec = RecommendationEngine.Recommend(Modules, steps, _ => ProgressStatus.NotStarted,
            Nodes(Node("x", SkillStatus.Available, 3), Node("y", SkillStatus.Available, 0)));

        Assert.Equal("b", rec!.Step.Id);
        Assert.Contains("laag", rec.Reason);
    }

    [Fact]
    public void AvoidsLockedSkills_WhenAnOpenAlternativeExists()
    {
        var steps = new List<ModuleStep> { Step("a", "m1", 1, "x"), Step("b", "m1", 2, "y") };
        var rec = RecommendationEngine.Recommend(Modules, steps, _ => ProgressStatus.NotStarted,
            Nodes(Node("x", SkillStatus.Locked, 0, "y"), Node("y", SkillStatus.Available, 1)));

        Assert.Equal("b", rec!.Step.Id);
    }

    [Fact]
    public void WhenEverythingIsLocked_ExplainsTheMissingPrerequisites()
    {
        var steps = new List<ModuleStep> { Step("a", "m1", 1, "x") };
        var rec = RecommendationEngine.Recommend(Modules, steps, _ => ProgressStatus.NotStarted,
            Nodes(Node("x", SkillStatus.Locked, 0, "base")));

        Assert.Equal("a", rec!.Step.Id);
        Assert.Contains("BASE", rec.Reason);
    }

    [Fact]
    public void WithoutSkillInformation_FallsBackToStepOrder()
    {
        var steps = new List<ModuleStep> { Step("a", "m1", 1), Step("b", "m1", 2) };
        Assert.Equal("a", RecommendationEngine.Recommend(Modules, steps, _ => ProgressStatus.NotStarted)!.Step.Id);
    }

    [Fact]
    public void NothingOpen_ReturnsNull()
    {
        var steps = new List<ModuleStep> { Step("a", "m1", 1) };
        Assert.Null(RecommendationEngine.Recommend(Modules, steps, _ => ProgressStatus.Completed));
    }
}

public class SkillGraphContentTests
{
    [Fact]
    public void EmbeddedGraph_IsValid_AndHasPrerequisites()
    {
        var content = ContentLoader.LoadEmbedded();
        var ids = content.Skills.Select(s => s.Id).ToHashSet();

        Assert.NotEmpty(content.Requires);
        Assert.All(content.Requires, kv =>
        {
            Assert.Contains(kv.Key, ids);
            Assert.All(kv.Value, r => Assert.Contains(r, ids));
        });
        Assert.Contains("owasp-top10", content.Requires["sql-injection"]);
    }

    [Fact]
    public void Loader_RejectsCyclesUnknownAndSelfPrerequisites()
    {
        var cycle = """
            skills:
              - { id: a, name: A, requires: [b] }
              - { id: b, name: B, requires: [a] }
            modules: []
            """;
        Assert.Contains(Assert.Throws<ContentValidationException>(() => ContentLoader.Parse([cycle])).Errors, e => e.Contains("cycle"));

        var bad = """
            skills:
              - { id: a, name: A, requires: [a, ghost] }
            modules: []
            """;
        var errors = Assert.Throws<ContentValidationException>(() => ContentLoader.Parse([bad])).Errors;
        Assert.Contains(errors, e => e.Contains("requires itself"));
        Assert.Contains(errors, e => e.Contains("unknown skill 'ghost'"));
    }

    [Fact]
    public void SkillGraph_ReturnsEmptyForUnknownSkills()
    {
        var graph = new SkillGraph(new Dictionary<string, IReadOnlyList<string>> { ["a"] = ["b"] });
        Assert.Equal(["b"], graph.RequiresOf("a"));
        Assert.Empty(graph.RequiresOf("zzz"));
    }
}
