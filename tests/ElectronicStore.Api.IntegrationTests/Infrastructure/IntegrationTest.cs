using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using ElectronicStore.Api.Data;
using ElectronicStore.Domain.Entities;

namespace ElectronicStore.Api.IntegrationTests.Infrastructure;

/// <summary>
/// Base class for API tests. Every test starts from an empty database (roles only).
/// These tests pin down the CURRENT behaviour of the API, quirks included, so the
/// Clean Architecture refactor can be checked against them.
/// </summary>
[Collection(nameof(ApiCollection))]
public abstract class IntegrationTest(ApiFactory factory) : IAsyncLifetime
{
    protected static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    protected ApiFactory Factory { get; } = factory;
    protected HttpClient Client { get; } = factory.CreateClient();
    protected TestData Data { get; } = new(factory);

    public Task InitializeAsync() => Factory.ResetDatabaseAsync();

    public Task DisposeAsync() => Task.CompletedTask;

    protected Task WithDbAsync(Func<ElectronicStoreContext, Task> action) => Factory.WithDbAsync(action);

    protected Task<T> WithDbAsync<T>(Func<ElectronicStoreContext, Task<T>> action) => Factory.WithDbAsync(action);

    /// <summary>Logs in through the real endpoint and returns a client carrying the access token.</summary>
    protected async Task<HttpClient> LoginAsync(string username, string password = TestData.Password)
    {
        var response = await Client.PostAsJsonAsync("api/Auth/login", new { username, password });
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        var client = Factory.CreateClient();
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", body.GetProperty("accessToken").GetString());
        return client;
    }

    protected Task<HttpClient> LoginAsync(Account account) => LoginAsync(account.Username);

    protected static async Task<JsonElement> ReadJsonAsync(HttpResponseMessage response) =>
        await response.Content.ReadFromJsonAsync<JsonElement>(Json);
}
