using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace CyberAcademy.IntegrationTests;

public class HealthEndpointTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Health_ReturnsOk()
    {
        var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        var response = await client.GetAsync("/health");
        Assert.True(response.StatusCode is HttpStatusCode.OK or HttpStatusCode.TemporaryRedirect);
    }

    [Fact]
    public async Task Responses_HaveSecurityHeaders()
    {
        var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        var response = await client.GetAsync("/health");
        Assert.Contains("nosniff", response.Headers.GetValues("X-Content-Type-Options"));
    }
}
