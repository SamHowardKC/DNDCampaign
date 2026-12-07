namespace BackEnd.Tests.Integration;

using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

// Starts the real app in memory (real Program.cs, real DI container, real middleware)
// and makes real HTTP calls to it, with no database involved.
// Unit tests build services by hand with mocks, so they can't notice a missing
// registration in Program.cs. This is the test that can.
public class SmokeTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public SmokeTests(WebApplicationFactory<Program> factory)
    {
        // Development turns on ASP.NET's check that every registered service can be
        // built at startup. That check is what catches "constructor needs X, X not registered".
        _factory = factory.WithWebHostBuilder(builder => builder.UseEnvironment("Development"));
    }

    [Fact]
    public async Task Health_AppStarts_ReturnsOk()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/health/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
