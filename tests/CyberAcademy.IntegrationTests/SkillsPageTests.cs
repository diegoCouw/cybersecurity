using System.Net;
using CyberAcademy.Application.Skills;
using CyberAcademy.Infrastructure;
using CyberAcademy.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CyberAcademy.IntegrationTests;

public class SkillsPageTests : IClassFixture<AcademyFactory>
{
    private readonly AcademyFactory _factory;

    public SkillsPageTests(AcademyFactory factory) => _factory = factory;

    [Fact]
    public async Task SkillsPage_ShowsTiersSkillsAndSelfAssessment()
    {
        var client = _factory.CreateSecureClient();
        var response = await client.GetAsync("/skills");
        var html = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Skill tree", html);
        Assert.Contains("Fundament", html);
        Assert.Contains("SQL injection", html);
        Assert.Contains("Bouwt voort op", html);
        Assert.Contains("Mijn inschatting", html);
    }

    [Fact]
    public async Task OlderDatabaseWithoutTheAssessmentTable_IsUpgradedOnStartup()
    {
        _ = _factory.CreateSecureClient(); // start the host
        await using (var scope = _factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AcademyDbContext>();
            await db.Database.ExecuteSqlRawAsync("DROP TABLE \"SkillAssessments\"");
        }

        await _factory.Services.InitializeAcademyAsync();

        await using var scope2 = _factory.Services.CreateAsyncScope();
        var service = scope2.ServiceProvider.GetRequiredService<SkillTreeService>();
        await service.SetSelfAssessmentAsync("sql-injection", 2);
        var tree = await service.GetAsync();
        Assert.Equal(2, tree.Nodes.Single(n => n.Id == "sql-injection").SelfLevel);
    }

    [Fact]
    public async Task Dashboard_StillRenders_WithTheSkillTreeRecommendation()
    {
        var client = _factory.CreateSecureClient();
        var html = await (await client.GetAsync("/")).Content.ReadAsStringAsync();

        Assert.Contains("Volgende aanbevolen stap", html);
        Assert.Contains("Bekijk de skill tree", html);
    }
}
