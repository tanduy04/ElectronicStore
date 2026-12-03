using System.Net;
using System.Net.Http.Json;
using ElectronicStore.Api.IntegrationTests.Infrastructure;

namespace ElectronicStore.Api.IntegrationTests.Security;

/// <summary>
/// Documents endpoints that currently accept anonymous callers although they change
/// back-office data. When one gets [Authorize], flip its test to expect 401.
/// See also OrderTests (refund).
/// </summary>
public class UnprotectedEndpointTests(ApiFactory factory) : IntegrationTest(factory)
{
    [Theory]
    [InlineData("POST", "api/Admin/index")]
    [InlineData("DELETE", "api/Admin/clear")]
    public async Task Back_office_endpoint_does_not_require_login(string method, string url)
    {
        var request = new HttpRequestMessage(new HttpMethod(method), url)
        {
            Content = method == "POST" ? JsonContent.Create(new { }) : null
        };

        var response = await Client.SendAsync(request);

        Assert.NotEqual(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.NotEqual(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
