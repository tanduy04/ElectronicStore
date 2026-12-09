using System.Net;
using System.Net.Http.Json;
using ElectronicStore.Api.IntegrationTests.Infrastructure;

namespace ElectronicStore.Api.IntegrationTests.Security;

public class SecurityTests(ApiFactory factory) : IntegrationTest(factory)
{
    [Theory]
    [InlineData("api/Auth/login", "RateLimiting:AuthPerMinute")]
    [InlineData("api/Auth/forgot-password", "RateLimiting:PasswordResetPer15Minutes")]
    [InlineData("api/Chatbot/send", "RateLimiting:ChatbotPerMinute")]
    public async Task Too_many_requests_from_one_client_get_429(string url, string limit)
    {
        await using var limited = Factory.WithWebHostBuilder(builder => builder.UseSetting(limit, "2"));
        var client = limited.CreateClient();
        var body = new { username = "x", password = "y", email = "nobody@test.local", message = "Xin chào" };

        await client.PostAsJsonAsync(url, body);
        await client.PostAsJsonAsync(url, body);
        var third = await client.PostAsJsonAsync(url, body);

        await AssertProblemAsync(third, HttpStatusCode.TooManyRequests, "RateLimit.Exceeded");
        Assert.True(third.Headers.Contains("Retry-After"));
    }

    [Theory]
    [InlineData("https://dienmayxanhvip.io.vn", true)]
    [InlineData("https://evil.example", false)]
    public async Task Only_the_frontend_may_call_from_a_browser(string origin, bool allowed)
    {
        var preflight = new HttpRequestMessage(HttpMethod.Options, "api/Auth/login");
        preflight.Headers.Add("Origin", origin);
        preflight.Headers.Add("Access-Control-Request-Method", "POST");

        var response = await Client.SendAsync(preflight);

        Assert.Equal(allowed, response.Headers.TryGetValues("Access-Control-Allow-Origin", out var origins));
        if (allowed)
            Assert.Equal([origin], origins!);
    }
}
