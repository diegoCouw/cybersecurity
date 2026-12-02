using System.Net;
using CyberAcademy.Application.Catalog;
using CyberAcademy.Application.Progress;
using CyberAcademy.Domain;
using CyberAcademy.Infrastructure;
using CyberAcademy.Infrastructure.Content;
using CyberAcademy.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CyberAcademy.IntegrationTests;

public class CatalogTests : IClassFixture<AcademyFactory>
{
    private readonly AcademyFactory _factory;

    public CatalogTests(AcademyFactory factory) => _factory = factory;

    [Fact]
    public async Task CatalogPage_ListsSeededCourses_AndLinksOpenInNewTab()
    {
        var client = _factory.CreateSecureClient();
        var response = await client.GetAsync("/catalogus");
        var html = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Pre Security", html);
        Assert.Contains("PortSwigger", html);
        Assert.Contains("target=\"_blank\"", html);
        Assert.Contains("rel=\"noopener noreferrer\"", html);
        Assert.Contains("Markeer als voltooid", html);
    }

    [Fact]
    public async Task SeedingTwice_DoesNotDuplicate_AndKeepsProgress()
    {
        await using (var scope = _factory.Services.CreateAsyncScope())
        {
            var progress = scope.ServiceProvider.GetRequiredService<ProgressService>();
            await progress.SetManualStatusAsync("m1-thm-presecurity", ProgressStatus.Completed);
        }

        await _factory.Services.InitializeAcademyAsync();
        await _factory.Services.InitializeAcademyAsync();

        await using var scope2 = _factory.Services.CreateAsyncScope();
        var db = scope2.ServiceProvider.GetRequiredService<AcademyDbContext>();
        var expected = ContentLoader.LoadEmbedded().Modules.SelectMany(m => m.Steps).Count();

        Assert.Equal(expected, await db.Steps.CountAsync());
        var items = await scope2.ServiceProvider.GetRequiredService<CatalogService>().GetItemsAsync();
        Assert.Equal(ProgressStatus.Completed, items.Single(i => i.Step.Id == "m1-thm-presecurity").Status);
    }

    [Fact]
    public async Task MarkingComplete_PersistsAcrossScopes()
    {
        await using (var scope = _factory.Services.CreateAsyncScope())
        {
            await scope.ServiceProvider.GetRequiredService<ProgressService>()
                .SetManualStatusAsync("m2-ps-sqli", ProgressStatus.Completed, "labs 1 t/m 5");
        }

        await using var scope2 = _factory.Services.CreateAsyncScope();
        var items = await scope2.ServiceProvider.GetRequiredService<CatalogService>()
            .GetItemsAsync(new CatalogFilter(Status: ProgressStatus.Completed));

        var item = Assert.Single(items, i => i.Step.Id == "m2-ps-sqli");
        Assert.Equal("labs 1 t/m 5", item.Notes);
        Assert.NotNull(item.CompletedAt);
    }

    [Fact]
    public async Task UnknownStep_IsRejected()
    {
        await using var scope = _factory.Services.CreateAsyncScope();
        var service = scope.ServiceProvider.GetRequiredService<ProgressService>();
        await Assert.ThrowsAsync<StepNotFoundException>(() => service.SetManualStatusAsync("does-not-exist", ProgressStatus.Completed));
    }
}

public class PageTests : IClassFixture<AcademyFactory>
{
    private readonly AcademyFactory _factory;

    public PageTests(AcademyFactory factory) => _factory = factory;

    private async Task<string> GetHtmlAsync(string url)
    {
        var response = await _factory.CreateSecureClient().GetAsync(url);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return await response.Content.ReadAsStringAsync();
    }

    [Fact]
    public async Task Dashboard_ShowsLevelCertificationsAndDisclaimer()
    {
        var html = await GetHtmlAsync("/");
        Assert.Contains("Level 1: Cyber Beginner", html);
        Assert.Contains("Certificeringsvoortgang", html);
        Assert.Contains("reikt geen certificaten uit", html);
        Assert.Contains("SC-900", html);
        Assert.DoesNotContain("AZ-500", html);
    }

    [Fact]
    public async Task Agenda_ShowsSessionsFromAgendaFile()
    {
        var html = await GetHtmlAsync("/agenda");
        Assert.Contains("S01", html);
        Assert.Contains("Accounts en omgeving", html);
    }

    [Fact]
    public async Task Exercises_ListsQuizzes()
    {
        var html = await GetHtmlAsync("/oefeningen");
        Assert.Contains("Quiz Fundamentals", html);
    }

    [Fact]
    public async Task QuizPage_DoesNotLeakAnswersOrExplanations()
    {
        var html = await GetHtmlAsync("/quiz/m1-quiz");
        Assert.Contains("Welk protocol zet een domeinnaam om in een IP-adres?", html);
        Assert.DoesNotContain("DNS (Domain Name System) vertaalt", html);
        Assert.DoesNotContain("Moderne clients controleren", html);
    }

    [Fact]
    public async Task QuizPage_ForUnknownQuiz_ShowsNotFound()
    {
        var html = await GetHtmlAsync("/quiz/does-not-exist");
        Assert.Contains("Quiz niet gevonden", html);
    }

    [Fact]
    public async Task PassingAQuiz_RaisesXpOnTheDashboard()
    {
        await using (var scope = _factory.Services.CreateAsyncScope())
        {
            var quizzes = scope.ServiceProvider.GetRequiredService<CyberAcademy.Application.Quiz.QuizService>();
            var view = await quizzes.GetQuizAsync("m1-quiz");
            var catalog = scope.ServiceProvider.GetRequiredService<CyberAcademy.Application.Quiz.IQuizCatalog>();
            var definition = catalog.Find("m1-quiz")!;
            var result = await quizzes.SubmitAsync("m1-quiz", definition.Questions.Select(q => (int?)q.CorrectIndex).ToList());
            Assert.True(result.Passed);
            Assert.Equal(view.Questions.Count, result.Total);
        }

        var html = await GetHtmlAsync("/");
        Assert.Contains("100 XP", html);
        Assert.Contains("Level 2: Security Explorer", html);
    }
}
