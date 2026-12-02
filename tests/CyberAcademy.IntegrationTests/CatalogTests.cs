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
