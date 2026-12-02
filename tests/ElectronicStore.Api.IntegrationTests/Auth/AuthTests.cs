using System.Net;
using System.Net.Http.Json;
using ElectronicStore.Api.IntegrationTests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Api.IntegrationTests.Auth;

public class AuthTests(ApiFactory factory) : IntegrationTest(factory)
{
    [Fact]
    public async Task Login_with_valid_credentials_returns_tokens_and_stores_refresh_token()
    {
        var (account, _) = await Data.CustomerAsync();

        var response = await Client.PostAsJsonAsync("api/Auth/login",
            new { username = account.Username, password = TestData.Password });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await ReadJsonAsync(response);
        Assert.False(string.IsNullOrEmpty(body.GetProperty("accessToken").GetString()));
        var refreshToken = body.GetProperty("refreshToken").GetString();
        Assert.True(await WithDbAsync(db => db.AccountTokens.AnyAsync(t => t.RefreshToken == refreshToken)));
    }

    [Fact]
    public async Task Login_with_wrong_password_returns_401()
    {
        var (account, _) = await Data.CustomerAsync();

        var response = await Client.PostAsJsonAsync("api/Auth/login",
            new { username = account.Username, password = "wrong-password" });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Contains("Incorrect username or password", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Login_with_deactivated_account_returns_401()
    {
        var (account, _) = await Data.CustomerAsync(isActive: false);

        var response = await Client.PostAsJsonAsync("api/Auth/login",
            new { username = account.Username, password = TestData.Password });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Contains("Account is deactivated", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Refresh_token_rotates_and_old_token_stops_working()
    {
        var (account, _) = await Data.CustomerAsync();
        var login = await ReadJsonAsync(await Client.PostAsJsonAsync("api/Auth/login",
            new { username = account.Username, password = TestData.Password }));
        var oldToken = login.GetProperty("refreshToken").GetString();

        var refreshed = await Client.PostAsJsonAsync("api/Auth/refresh-token", new { refreshToken = oldToken });
        var reused = await Client.PostAsJsonAsync("api/Auth/refresh-token", new { refreshToken = oldToken });

        Assert.Equal(HttpStatusCode.OK, refreshed.StatusCode);
        Assert.NotEqual(oldToken, (await ReadJsonAsync(refreshed)).GetProperty("refreshToken").GetString());
        Assert.Equal(HttpStatusCode.Unauthorized, reused.StatusCode);
    }

    [Fact]
    public async Task Register_creates_customer_account()
    {
        var response = await Client.PostAsJsonAsync("api/Auth/register", new
        {
            username = "newcustomer",
            password = "Secret@123",
            email = "new@test.local",
            phoneNumber = "0911222333",
            fullName = "New Customer"
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var customer = await WithDbAsync(db => db.Customers
            .Include(c => c.Account).ThenInclude(a => a!.Role)
            .SingleAsync(c => c.Phone == "0911222333"));
        Assert.Equal("Customer", customer.Account!.Role.RoleName);
        Assert.Equal(0, customer.Point);
    }

    [Fact]
    public async Task Register_with_existing_email_returns_400()
    {
        var (account, _) = await Data.CustomerAsync();

        var response = await Client.PostAsJsonAsync("api/Auth/register", new
        {
            username = "anotheruser",
            password = "Secret@123",
            email = account.Email,
            phoneNumber = "0911222334",
            fullName = "Someone"
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("Email already exists", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Register_with_guest_phone_links_guest_and_also_creates_a_duplicate_customer()
    {
        // Current behaviour (likely a bug): the guest record gets linked AND a second customer is added.
        await Data.GuestCustomerAsync("0933444555");

        var response = await Client.PostAsJsonAsync("api/Auth/register", new
        {
            username = "guestturnedmember",
            password = "Secret@123",
            email = "guest@test.local",
            phoneNumber = "0933444555",
            fullName = "Former Guest"
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var customers = await WithDbAsync(db => db.Customers.Where(c => c.Phone == "0933444555").ToListAsync());
        Assert.Equal(2, customers.Count);
        Assert.All(customers, c => Assert.NotNull(c.AccountId));
    }

    [Fact]
    public async Task Anonymous_request_to_protected_endpoint_returns_401()
    {
        var response = await Client.GetAsync("api/Statistics/by-day");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Customer_cannot_access_staff_endpoint()
    {
        var (account, _) = await Data.CustomerAsync();
        var client = await LoginAsync(account);

        var response = await client.GetAsync("api/Statistics/by-day");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
