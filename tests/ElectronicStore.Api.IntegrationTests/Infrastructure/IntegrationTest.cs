using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using ElectronicStore.Domain.Entities;
using ElectronicStore.Infrastructure.Persistence;

namespace ElectronicStore.Api.IntegrationTests.Infrastructure;

/// <summary>
/// Base class for API tests. Every test starts from an empty database (roles only).
/// These tests pin down the behaviour of the API, so refactoring can be checked against them.
/// </summary>
[Collection(nameof(ApiCollection))]
public abstract class IntegrationTest(ApiFactory factory) : IAsyncLifetime
{
    protected static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    protected ApiFactory Factory { get; } = factory;
    protected HttpClient Client { get; } = factory.CreateClient();
    protected TestData Data { get; } = new(factory);

    public Task InitializeAsync() => Factory.ResetAsync();

    public Task DisposeAsync() => Task.CompletedTask;

    protected Task WithDbAsync(Func<AppDbContext, Task> action) => Factory.WithDbAsync(action);

    protected Task<T> WithDbAsync<T>(Func<AppDbContext, Task<T>> action) => Factory.WithDbAsync(action);

    /// <summary>Logs in through the real endpoint and returns a client carrying the access token.</summary>
    protected async Task<HttpClient> LoginAsync(string username, string password = TestData.Password)
    {
        var response = await Client.PostAsJsonAsync("api/Auth/login", new { username, password });
        response.EnsureSuccessStatusCode();
        var tokens = await ReadJsonAsync(response);

        var client = Factory.CreateClient();
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", tokens.GetProperty("accessToken").GetString());
        return client;
    }

    protected Task<HttpClient> LoginAsync(Account account) => LoginAsync(account.Username);

    /// <summary>The whole body: <c>{ success, data, message, error, traceId }</c>.</summary>
    protected static async Task<JsonElement> ReadBodyAsync(HttpResponseMessage response) =>
        await response.Content.ReadFromJsonAsync<JsonElement>(Json);

    /// <summary>Asserts a successful response and returns its <c>data</c>.</summary>
    protected static async Task<JsonElement> ReadJsonAsync(HttpResponseMessage response)
    {
        var body = await ReadBodyAsync(response);
        Assert.True(body.GetProperty("success").GetBoolean(), body.ToString());
        return body.GetProperty("data");
    }

    /// <summary>Asserts a successful response and returns its <c>message</c>.</summary>
    protected static async Task<string?> ReadMessageAsync(HttpResponseMessage response)
    {
        var body = await ReadBodyAsync(response);
        Assert.True(body.GetProperty("success").GetBoolean(), body.ToString());
        return body.GetProperty("message").GetString();
    }

    /// <summary>Asserts a failed response with the given status and error code, and returns its body.</summary>
    protected static async Task<JsonElement> AssertErrorAsync(
        HttpResponseMessage response, HttpStatusCode status, string code)
    {
        Assert.Equal(status, response.StatusCode);

        var body = await ReadBodyAsync(response);
        Assert.False(body.GetProperty("success").GetBoolean());
        Assert.Equal(code, body.GetProperty("error").GetProperty("code").GetString());
        Assert.False(string.IsNullOrEmpty(body.GetProperty("message").GetString()));
        Assert.False(string.IsNullOrEmpty(body.GetProperty("traceId").GetString()));

        return body;
    }

    /// <summary>Asserts a 400 from request validation that names every invalid field.</summary>
    protected static async Task AssertValidationErrorAsync(HttpResponseMessage response, params string[] fields)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var body = await ReadBodyAsync(response);
        Assert.Equal("Validation.Failed", body.GetProperty("error").GetProperty("code").GetString());
        var errors = body.GetProperty("error").GetProperty("details");
        Assert.All(fields, field => Assert.True(errors.TryGetProperty(field, out _), $"No error for '{field}'."));
    }
}
