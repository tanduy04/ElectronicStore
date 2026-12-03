using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using ElectronicStore.Api.IntegrationTests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Api.IntegrationTests.Auth;

public class AuthTests(ApiFactory factory) : IntegrationTest(factory)
{
    [Fact]
    public async Task Login_with_valid_credentials_returns_tokens_and_stores_only_the_refresh_token_hash()
    {
        var (account, _) = await Data.CustomerAsync();

        var response = await Client.PostAsJsonAsync("api/Auth/login",
            new { username = account.Username, password = TestData.Password });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await ReadJsonAsync(response);
        Assert.False(string.IsNullOrEmpty(body.GetProperty("accessToken").GetString()));
        var refreshToken = body.GetProperty("refreshToken").GetString();
        var storedHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(refreshToken!)));
        Assert.True(await WithDbAsync(db => db.AccountTokens.AnyAsync(t => t.RefreshToken == storedHash)));
        Assert.False(await WithDbAsync(db => db.AccountTokens.AnyAsync(t => t.RefreshToken == refreshToken)));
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
    public async Task Register_with_guest_phone_links_the_guest_record()
    {
        var guest = await Data.GuestCustomerAsync("0933444555");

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
        var customer = Assert.Single(customers);
        Assert.Equal(guest.CustomerId, customer.CustomerId);
        Assert.NotNull(customer.AccountId);
        Assert.Equal("Former Guest", customer.FullName);
    }

    [Fact]
    public async Task Register_with_existing_username_returns_400()
    {
        var (account, _) = await Data.CustomerAsync(username: "takenusername");

        var response = await Client.PostAsJsonAsync("api/Auth/register", new
        {
            username = account.Username,
            password = "Secret@123",
            email = "other@test.local",
            phoneNumber = "0911222335",
            fullName = "Someone"
        });

        await AssertProblemAsync(response, HttpStatusCode.BadRequest, "Account.UsernameTaken");
    }

    [Fact]
    public async Task Register_with_member_phone_returns_400()
    {
        await Data.CustomerAsync(phone: "0911222336");

        var response = await Client.PostAsJsonAsync("api/Auth/register", new
        {
            username = "phoneowner2",
            password = "Secret@123",
            email = "phone@test.local",
            phoneNumber = "0911222336",
            fullName = "Someone"
        });

        await AssertProblemAsync(response, HttpStatusCode.BadRequest, "Account.PhoneTaken");
    }

    [Fact]
    public async Task Register_with_weak_password_and_bad_phone_returns_validation_errors()
    {
        var response = await Client.PostAsJsonAsync("api/Auth/register", new
        {
            username = "short",
            password = "weak",
            email = "not-an-email",
            phoneNumber = "123",
            fullName = ""
        });

        await AssertValidationErrorAsync(response, "Username", "Password", "Email", "PhoneNumber", "FullName");
    }

    [Fact]
    public async Task Refresh_token_of_deactivated_account_returns_401()
    {
        var (account, _) = await Data.CustomerAsync();
        var refreshToken = await LoginForRefreshTokenAsync(account.Username);
        await WithDbAsync(async db =>
        {
            var stored = await db.Accounts.SingleAsync(a => a.AccountId == account.AccountId);
            stored.SetActive(false);
            await db.SaveChangesAsync();
        });

        var response = await Client.PostAsJsonAsync("api/Auth/refresh-token", new { refreshToken });

        await AssertProblemAsync(response, HttpStatusCode.Unauthorized, "Auth.AccountDeactivated");
    }

    [Fact]
    public async Task Change_password_replaces_the_password_and_ends_every_session()
    {
        var (account, _) = await Data.CustomerAsync();
        var refreshToken = await LoginForRefreshTokenAsync(account.Username);
        var client = await LoginAsync(account);

        var response = await client.PostAsJsonAsync("api/Auth/change-password",
            new { oldPassword = TestData.Password, newPassword = "NewSecret@1" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Password changed successfully", await response.Content.ReadAsStringAsync());
        await LoginAsync(account.Username, "NewSecret@1");
        var refreshed = await Client.PostAsJsonAsync("api/Auth/refresh-token", new { refreshToken });
        Assert.Equal(HttpStatusCode.Unauthorized, refreshed.StatusCode);
    }

    [Fact]
    public async Task Change_password_with_wrong_old_password_returns_400()
    {
        var (account, _) = await Data.CustomerAsync();
        var client = await LoginAsync(account);

        var response = await client.PostAsJsonAsync("api/Auth/change-password",
            new { oldPassword = "Wrong@123", newPassword = "NewSecret@1" });

        await AssertProblemAsync(response, HttpStatusCode.BadRequest, "Auth.IncorrectOldPassword");
    }

    [Fact]
    public async Task Forgot_password_emails_a_strong_password_that_works()
    {
        var (account, _) = await Data.CustomerAsync();

        var response = await Client.PostAsJsonAsync("api/Auth/forgot-password", new { email = account.Email });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var email = Assert.Single(Factory.Emails.Sent);
        Assert.Equal(("NewPassword", account.Email), (email.Kind, email.To));
        Assert.Matches(@"^(?=.*[A-Za-z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$", email.Detail);
        await LoginAsync(account.Username, email.Detail);
    }

    [Fact]
    public async Task Forgot_password_with_unknown_email_returns_400()
    {
        var response = await Client.PostAsJsonAsync("api/Auth/forgot-password", new { email = "nobody@test.local" });

        await AssertProblemAsync(response, HttpStatusCode.BadRequest, "Auth.EmailNotFound");
        Assert.Empty(Factory.Emails.Sent);
    }

    [Fact]
    public async Task Customer_profile_shows_customer_fields()
    {
        var (account, customer) = await Data.CustomerAsync(point: 7);
        var client = await LoginAsync(account);

        var profile = await ReadJsonAsync(await client.GetAsync("api/Auth/get-my-profile"));

        Assert.Equal("Customer", profile.GetProperty("roleName").GetString());
        Assert.Equal(customer.CustomerId, profile.GetProperty("customerId").GetInt32());
        Assert.Equal(7, profile.GetProperty("point").GetInt32());
        Assert.Equal("http://test/Image/AvatarAccount/default-avatar.jpg", profile.GetProperty("imageUrl").GetString());
    }

    [Fact]
    public async Task Employee_profile_shows_employee_fields()
    {
        var (account, employee) = await Data.EmployeeAsync();
        var client = await LoginAsync(account);

        var profile = await ReadJsonAsync(await client.GetAsync("api/Auth/get-my-profile"));

        Assert.Equal("Employee", profile.GetProperty("roleName").GetString());
        Assert.Equal(employee.EmployeeId, profile.GetProperty("employeeId").GetInt32());
        Assert.Equal(employee.Position, profile.GetProperty("position").GetString());
    }

    private async Task<string> LoginForRefreshTokenAsync(string username)
    {
        var login = await ReadJsonAsync(await Client.PostAsJsonAsync("api/Auth/login",
            new { username, password = TestData.Password }));
        return login.GetProperty("refreshToken").GetString()!;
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
