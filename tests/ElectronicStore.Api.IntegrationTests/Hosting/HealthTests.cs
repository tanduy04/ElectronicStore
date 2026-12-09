using System.Net;
using ElectronicStore.Api.IntegrationTests.Infrastructure;

namespace ElectronicStore.Api.IntegrationTests.Hosting;

public class HealthTests(ApiFactory factory) : IntegrationTest(factory)
{
    [Fact]
    public async Task Liveness_only_needs_the_process()
    {
        var response = await Client.GetAsync("health/live");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Health_reports_each_dependency_and_an_unreachable_qdrant_only_degrades()
    {
        // The tests point Qdrant at a closed port.
        var response = await Client.GetAsync("health");
        var body = await ReadBodyAsync(response);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Degraded", body.GetProperty("status").GetString());
        Assert.Equal("Healthy", body.GetProperty("checks").GetProperty("database").GetString());
        Assert.Equal("Degraded", body.GetProperty("checks").GetProperty("qdrant").GetString());
        Assert.DoesNotContain("127.0.0.1", body.ToString());
    }
}
