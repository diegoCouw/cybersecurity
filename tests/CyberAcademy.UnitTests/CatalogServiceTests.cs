using CyberAcademy.Application.Catalog;
using CyberAcademy.Domain;
using CyberAcademy.UnitTests.Fakes;
using Xunit;

namespace CyberAcademy.UnitTests;

public class CatalogServiceTests
{
    private static CatalogService Create(FakeProgressRepository? progress = null) =>
        new(new FakeCatalogRepository(TestData.Modules()), progress ?? new FakeProgressRepository());

    [Fact]
    public async Task Returns_OnlyExternalSteps_WithDefaultStatusNotStarted()
    {
        var items = await Create().GetItemsAsync();
        Assert.Equal(["a", "b"], items.Select(i => i.Step.Id).ToArray());
        Assert.All(items, i => Assert.Equal(ProgressStatus.NotStarted, i.Status));
    }

    [Fact]
    public async Task Filters_ByPlatform()
    {
        var items = await Create().GetItemsAsync(new CatalogFilter(Platform: Platform.PortSwigger));
        Assert.Equal("b", Assert.Single(items).Step.Id);
    }

    [Fact]
    public async Task Filters_ByStatus_UsingStoredProgress()
    {
        var progress = new FakeProgressRepository();
        progress.Store["a"] = new UserProgress { StepId = "a", Status = ProgressStatus.Completed };

        var completed = await Create(progress).GetItemsAsync(new CatalogFilter(Status: ProgressStatus.Completed));
        Assert.Equal("a", Assert.Single(completed).Step.Id);

        var notStarted = await Create(progress).GetItemsAsync(new CatalogFilter(Status: ProgressStatus.NotStarted));
        Assert.Equal("b", Assert.Single(notStarted).Step.Id);
    }

    [Theory]
    [InlineData("sql", "b")]
    [InlineData("NETWORKING", "a")]
    [InlineData("  alpha ", "a")]
    public async Task Search_MatchesTitleOrTopic_CaseInsensitive(string term, string expectedId)
    {
        var items = await Create().GetItemsAsync(new CatalogFilter(Search: term));
        Assert.Equal(expectedId, Assert.Single(items).Step.Id);
    }

    [Fact]
    public async Task Search_WithNoMatch_ReturnsEmpty()
    {
        var items = await Create().GetItemsAsync(new CatalogFilter(Search: "zzz"));
        Assert.Empty(items);
    }
}
