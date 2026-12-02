using System.Net;
using CyberAcademy.Application.Challenges;
using CyberAcademy.Infrastructure.Content;
using Microsoft.AspNetCore.Mvc.Testing;
using VulnerableShop;
using Xunit;

namespace VulnerableShop.Tests;

/// <summary>
/// Proves that the labs are solvable as intended, that nothing else leaks, and that the catalogue hashes match the lab flags.
/// One test class only: the lab keeps a process-wide in-memory database.
/// </summary>
public class VulnerableShopTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public VulnerableShopTests(WebApplicationFactory<Program> factory) => _client = factory.CreateClient();

    private async Task<string> GetAsync(string pathAndQuery)
    {
        var response = await _client.GetAsync(pathAndQuery);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return await response.Content.ReadAsStringAsync();
    }

    [Fact]
    public async Task NormalBrowsing_ShowsReleasedProducts_AndNoFlags()
    {
        var html = await GetAsync("/?category=Gadgets");
        Assert.Contains("Usb-hub", html);
        Assert.DoesNotContain("Aurora", html);
        Assert.DoesNotContain("CYBER{", html);
        Assert.DoesNotContain("CYBER{", await GetAsync("/search?q=hub"));
    }

    [Fact]
    public async Task Lab1_TautologyInjection_RevealsHiddenProduct()
    {
        var html = await GetAsync("/?category=" + Uri.EscapeDataString("Gadgets' OR 1=1--"));
        Assert.Contains(LabFlags.HiddenProduct, html);
    }

    [Fact]
    public async Task Lab1_SingleQuote_ShowsDatabaseError_AsAHint()
    {
        var html = await GetAsync("/?category=" + Uri.EscapeDataString("'"));
        Assert.Contains("Databasefout", html);
    }

    [Fact]
    public async Task Lab2_UnionInjection_RevealsStaffPassword()
    {
        var html = await GetAsync("/search?q=" + Uri.EscapeDataString("zzz' UNION SELECT id, username, password FROM staff--"));
        Assert.Contains(LabFlags.StaffPassword, html);
    }

    [Fact]
    public async Task Injection_CannotModifyData()
    {
        await _client.GetAsync("/?category=" + Uri.EscapeDataString("x'; DROP TABLE products;--"));
        await _client.GetAsync("/?category=" + Uri.EscapeDataString("x'; DELETE FROM staff;--"));

        Assert.Contains("Usb-hub", await GetAsync("/?category=Gadgets"));
        Assert.Contains(LabFlags.StaffPassword, await GetAsync("/search?q=" + Uri.EscapeDataString("zzz' UNION SELECT id, username, password FROM staff--")));
    }

    [Fact]
    public async Task UserInput_IsHtmlEncodedInTheOutput()
    {
        var html = await GetAsync("/search?q=" + Uri.EscapeDataString("<script>alert(1)</script>"));
        Assert.DoesNotContain("<script>alert(1)</script>", html);
        Assert.Contains("&lt;script&gt;", html);
    }

    [Theory]
    [InlineData("http://evil.example/")]
    [InlineData("http://192.168.1.10/")]
    public async Task RequestsWithNonLocalHost_AreRejected(string url)
    {
        var response = await _client.GetAsync(url);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public void CatalogueHashes_MatchTheLabFlags()
    {
        var catalog = ChallengeCatalog.LoadEmbedded(ContentLoader.LoadEmbedded());
        Assert.Equal(ChallengeService.HashFlag(LabFlags.HiddenProduct), catalog.Find("m2-lab-sqli-1")!.FlagSha256);
        Assert.Equal(ChallengeService.HashFlag(LabFlags.StaffPassword), catalog.Find("m2-lab-sqli-2")!.FlagSha256);
    }
}
