using CyberAcademy.Application.Challenges;
using CyberAcademy.Application.Gamification;
using CyberAcademy.Application.Progress;
using CyberAcademy.Domain;
using CyberAcademy.Infrastructure.Content;
using CyberAcademy.UnitTests.Fakes;
using Xunit;

namespace CyberAcademy.UnitTests;

public class ChallengeServiceTests
{
    private const string Flag = "CYBER{test-flag}";
    private static readonly DateTimeOffset T0 = new(2026, 12, 2, 12, 0, 0, TimeSpan.Zero);

    private sealed class FakeChallengeCatalog(params ChallengeDefinition[] items) : IChallengeCatalog
    {
        public ChallengeDefinition? Find(string stepId) => items.FirstOrDefault(c => c.StepId == stepId);
    }

    private static (ChallengeService Service, FakeProgressRepository Repo, ModuleStep Step) Create()
    {
        var modules = TestData.Modules();
        var step = new ModuleStep { Id = "lab1", ModuleId = "m1", Order = 4, Kind = StepKind.Lab, Platform = Platform.Academy, Title = "Lab", Xp = 100 };
        modules[0].Steps.Add(step);
        var definition = new ChallengeDefinition("lab1", "scenario", "objective", "http://localhost:8081/",
            ChallengeService.HashFlag(Flag), ["hint one", "hint two", "hint three"]);
        var repo = new FakeProgressRepository();
        return (new ChallengeService(new FakeChallengeCatalog(definition), new FakeCatalogRepository(modules), repo, new FakeClock(T0)), repo, step);
    }

    [Fact]
    public async Task View_ShowsNoHintsAndNeverTheFlag_Initially()
    {
        var (service, _, _) = Create();
        var view = await service.GetAsync("lab1");

        Assert.Empty(view.RevealedHints);
        Assert.Equal(3, view.TotalHints);
        Assert.False(view.Completed);
        var json = System.Text.Json.JsonSerializer.Serialize(view);
        Assert.DoesNotContain(Flag, json);
        Assert.DoesNotContain(ChallengeService.HashFlag(Flag), json);
    }

    [Fact]
    public async Task RevealingHints_GoesInOrder_AndStopsAtTheLast()
    {
        var (service, repo, _) = Create();
        var first = await service.RevealNextHintAsync("lab1");
        Assert.Equal(["hint one"], first.RevealedHints);

        await service.RevealNextHintAsync("lab1");
        var third = await service.RevealNextHintAsync("lab1");
        var fourth = await service.RevealNextHintAsync("lab1");

        Assert.Equal(["hint one", "hint two", "hint three"], third.RevealedHints);
        Assert.Equal(3, fourth.HintsUsed);
        Assert.Equal(3, repo.Store["lab1"].HintsUsed);
        Assert.Equal(ProgressStatus.InProgress, repo.Store["lab1"].Status);
    }

    [Fact]
    public async Task CorrectFlag_Completes_WithFullXp_WhenNoHintsUsed()
    {
        var (service, repo, step) = Create();
        var result = await service.SubmitFlagAsync("lab1", "  " + Flag + " ");

        Assert.True(result.Correct);
        var stored = repo.Store["lab1"];
        Assert.Equal(ProgressStatus.Completed, stored.Status);
        Assert.Equal(ProgressSource.Validated, stored.Source);
        Assert.Equal(T0, stored.CompletedAt);
        Assert.Equal(100, XpCalculator.XpFor(step, stored));
    }

    [Fact]
    public async Task HintsReduceXp()
    {
        var (service, repo, step) = Create();
        await service.RevealNextHintAsync("lab1");
        await service.RevealNextHintAsync("lab1");
        await service.SubmitFlagAsync("lab1", Flag);

        Assert.Equal(80, XpCalculator.XpFor(step, repo.Store["lab1"]));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    [InlineData("cyber{test-flag}")]
    [InlineData("CYBER{wrong}")]
    public async Task WrongOrEmptyFlag_DoesNotComplete_AndCostsNothing(string? attempt)
    {
        var (service, repo, step) = Create();
        var result = await service.SubmitFlagAsync("lab1", attempt);

        Assert.False(result.Correct);
        Assert.False(repo.Store.ContainsKey("lab1"));
        Assert.Equal(0, XpCalculator.XpFor(step, null));
    }

    [Fact]
    public async Task OverlongFlag_IsRejected()
    {
        var (service, _, _) = Create();
        var result = await service.SubmitFlagAsync("lab1", new string('a', ChallengeService.MaxFlagLength + 1));
        Assert.False(result.Correct);
    }

    [Fact]
    public async Task AfterCompletion_HintsAreFree_AndXpDoesNotChange()
    {
        var (service, repo, step) = Create();
        await service.SubmitFlagAsync("lab1", Flag);
        var xpBefore = XpCalculator.XpFor(step, repo.Store["lab1"]);

        await service.RevealNextHintAsync("lab1");
        await service.RevealNextHintAsync("lab1");

        Assert.Equal(0, repo.Store["lab1"].HintsUsed);
        Assert.Equal(xpBefore, XpCalculator.XpFor(step, repo.Store["lab1"]));
    }

    [Fact]
    public async Task SubmittingAgainAfterCompletion_KeepsOriginalCompletion()
    {
        var (service, repo, _) = Create();
        await service.SubmitFlagAsync("lab1", Flag);
        var completedAt = repo.Store["lab1"].CompletedAt;

        var again = await service.SubmitFlagAsync("lab1", Flag);

        Assert.True(again.Correct);
        Assert.True(again.AlreadyCompleted);
        Assert.Equal(completedAt, repo.Store["lab1"].CompletedAt);
    }

    [Fact]
    public async Task UnknownStep_AndNonLabStep_Throw()
    {
        var (service, _, _) = Create();
        await Assert.ThrowsAsync<StepNotFoundException>(() => service.GetAsync("nope"));
        await Assert.ThrowsAsync<ChallengeNotFoundException>(() => service.GetAsync("q"));
    }

    [Fact]
    public void HashFlag_IsLowercaseHex_AndTrimsWhitespace()
    {
        var hash = ChallengeService.HashFlag(" abc ");
        Assert.Equal(ChallengeService.HashFlag("abc"), hash);
        Assert.Matches("^[0-9a-f]{64}$", hash);
        Assert.Equal("ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad", hash);
    }
}

public class ChallengeContentTests
{
    [Fact]
    public void EmbeddedChallenges_AreValid_AndCoverEveryLabStep()
    {
        var content = ContentLoader.LoadEmbedded();
        var catalog = ChallengeCatalog.LoadEmbedded(content);

        var labSteps = content.Modules.SelectMany(m => m.Steps).Where(s => s.Kind is StepKind.Lab or StepKind.Challenge).Select(s => s.Id).ToList();
        Assert.NotEmpty(labSteps);
        foreach (var id in labSteps) Assert.NotNull(catalog.Find(id));
        Assert.Equal(labSteps.Count, catalog.All.Count);
    }

    [Fact]
    public void EmbeddedChallenges_OnlyPointToLocalLabs_AndStoreNoPlainFlags()
    {
        var catalog = ChallengeCatalog.LoadEmbedded(ContentLoader.LoadEmbedded());
        Assert.All(catalog.All, c =>
        {
            if (c.LabUrl is not null) Assert.True(ChallengeCatalog.IsLocalLabUrl(c.LabUrl), c.LabUrl);
            Assert.DoesNotMatch(@"CYBER\{(?!\.\.\.\})", c.Scenario + c.Objective + string.Join(' ', c.Hints));
            Assert.True(c.Hints.Count >= 2);
        });
    }

    [Theory]
    [InlineData("http://localhost:8081/", true)]
    [InlineData("http://127.0.0.1:8081/", true)]
    [InlineData("http://example.com/", false)]
    [InlineData("http://localhost.evil.example/", false)]
    [InlineData("ftp://localhost/", false)]
    [InlineData("not a url", false)]
    public void IsLocalLabUrl_AcceptsOnlyLocalhost(string url, bool expected) =>
        Assert.Equal(expected, ChallengeCatalog.IsLocalLabUrl(url));

    [Fact]
    public void Parse_RejectsBadChallenges()
    {
        var content = ContentLoader.LoadEmbedded();
        var yaml = """
            challenges:
              - stepId: m2-lab-sqli-1
                labUrl: http://example.com/
                flagSha256: NOTAHASH
                scenario: s
                objective: o
                hints: [only one]
              - stepId: does-not-exist
                flagSha256: ab94c2d23a58de3ce0d8c11c9fe4fba25c44f6a19c38897f30054b16a4e96831
                scenario: s
                objective: o
                hints: [a, b]
              - stepId: m2-quiz
                flagSha256: ab94c2d23a58de3ce0d8c11c9fe4fba25c44f6a19c38897f30054b16a4e96831
                scenario: s
                objective: o
                hints: [a, b]
            """;
        var ex = Assert.Throws<ContentValidationException>(() => ChallengeCatalog.Parse([yaml], content));
        Assert.Contains(ex.Errors, e => e.Contains("labUrl"));
        Assert.Contains(ex.Errors, e => e.Contains("flagSha256"));
        Assert.Contains(ex.Errors, e => e.Contains("at least two hints"));
        Assert.Contains(ex.Errors, e => e.Contains("unknown step"));
        Assert.Contains(ex.Errors, e => e.Contains("not of kind Lab or Challenge"));
    }

    [Fact]
    public void Parse_RequiresLabUrlOrInstructions()
    {
        var content = ContentLoader.LoadEmbedded();
        var yaml = """
            challenges:
              - stepId: m3-code-sqli
                flagSha256: ab94c2d23a58de3ce0d8c11c9fe4fba25c44f6a19c38897f30054b16a4e96831
                scenario: s
                objective: o
                hints: [a, b]
            """;
        var ex = Assert.Throws<ContentValidationException>(() => ChallengeCatalog.Parse([yaml], content));
        Assert.Contains(ex.Errors, e => e.Contains("labUrl or instructions"));
    }

    [Fact]
    public void CodeChallenges_HaveInstructions_AndNoLabUrl()
    {
        var catalog = ChallengeCatalog.LoadEmbedded(ContentLoader.LoadEmbedded());
        foreach (var id in new[] { "m3-code-sqli", "m3-code-password", "m3-code-path" })
        {
            var c = catalog.Find(id)!;
            Assert.Null(c.LabUrl);
            Assert.False(string.IsNullOrWhiteSpace(c.Instructions));
        }
    }
}
