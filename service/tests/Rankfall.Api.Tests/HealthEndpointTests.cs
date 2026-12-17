using System.Net.Http.Json;

using Microsoft.AspNetCore.Mvc.Testing;

namespace Rankfall.Api.Tests;

public sealed class HealthEndpointTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Health_reports_ok_and_the_api_version()
    {
        using var client = factory.CreateClient();

        var health = await client.GetFromJsonAsync<HealthResponse>("/health");

        Assert.NotNull(health);
        Assert.Equal("ok", health.Status);
        Assert.Equal(ApiInfo.Version, health.ApiVersion);
    }
}
