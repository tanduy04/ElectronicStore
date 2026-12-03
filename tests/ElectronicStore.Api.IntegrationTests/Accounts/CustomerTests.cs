using System.Net;
using System.Text.Json;
using ElectronicStore.Api.IntegrationTests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Api.IntegrationTests.Accounts;

public class CustomerTests(ApiFactory factory) : IntegrationTest(factory)
{
    [Fact]
    public async Task Staff_list_customers_newest_first_with_guests()
    {
        var (_, member) = await Data.CustomerAsync();
        var guest = await Data.GuestCustomerAsync("0977000111");
        var (staff, _) = await Data.EmployeeAsync();
        var client = await LoginAsync(staff);

        var page = await ReadJsonAsync(await client.GetAsync("api/Customers"));

        Assert.Equal(2, page.GetProperty("totalItems").GetInt32());
        Assert.Equal(10, page.GetProperty("pageSize").GetInt32());
        var data = page.GetProperty("data");
        Assert.Equal(guest.CustomerId, data[0].GetProperty("customerId").GetInt32());
        Assert.Equal(JsonValueKind.Null, data[0].GetProperty("email").ValueKind);
        Assert.Equal(member.CustomerId, data[1].GetProperty("customerId").GetInt32());
        Assert.True(data[1].GetProperty("isActive").GetBoolean());
    }

    [Fact]
    public async Task Customer_sees_own_record()
    {
        var (account, customer) = await Data.CustomerAsync();
        var client = await LoginAsync(account);

        var response = await client.GetAsync($"api/Customers/{customer.CustomerId}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(account.Email, (await ReadJsonAsync(response)).GetProperty("email").GetString());
    }

    [Fact]
    public async Task Customer_cannot_see_another_customer()
    {
        var (account, _) = await Data.CustomerAsync();
        var (_, other) = await Data.CustomerAsync();
        var client = await LoginAsync(account);

        var response = await client.GetAsync($"api/Customers/{other.CustomerId}");

        await AssertProblemAsync(response, HttpStatusCode.Forbidden, "Customer.Forbidden");
    }

    [Fact]
    public async Task Search_by_phone_finds_matches_or_returns_404()
    {
        await Data.CustomerAsync(phone: "0912345678");
        var (staff, _) = await Data.EmployeeAsync();
        var client = await LoginAsync(staff);

        var found = await ReadJsonAsync(await client.GetAsync("api/Customers/search?phone=2345"));
        var missing = await client.GetAsync("api/Customers/search?phone=9999");
        var empty = await client.GetAsync("api/Customers/search");

        Assert.Equal(1, found.GetArrayLength());
        await AssertProblemAsync(missing, HttpStatusCode.NotFound, "Customer.NoMatch");
        await AssertValidationErrorAsync(empty, "Phone");
    }

    [Fact]
    public async Task Staff_update_changes_contact_email_and_status()
    {
        var (account, customer) = await Data.CustomerAsync();
        var (staff, _) = await Data.EmployeeAsync();
        var client = await LoginAsync(staff);

        var response = await client.PutAsync($"api/Customers/{customer.CustomerId}", Forms.Multipart(
            ("Email", "changed@test.local"), ("PhoneNumber", "0900000001"), ("IsActive", "false"),
            ("Address", "2 New Street"), ("FullName", "Changed Name")));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var stored = await WithDbAsync(db => db.Customers.Include(c => c.Account)
            .SingleAsync(c => c.CustomerId == customer.CustomerId));
        Assert.Equal(("Changed Name", "0900000001", "2 New Street"), (stored.FullName, stored.Phone, stored.Address));
        Assert.Equal("changed@test.local", stored.Account!.Email);
        Assert.False(stored.Account.IsActive);
    }

    [Fact]
    public async Task Staff_update_with_taken_email_returns_400()
    {
        var (_, customer) = await Data.CustomerAsync();
        var (other, _) = await Data.CustomerAsync();
        var (staff, _) = await Data.EmployeeAsync();
        var client = await LoginAsync(staff);

        var response = await client.PutAsync($"api/Customers/{customer.CustomerId}", Forms.Multipart(
            ("Email", other.Email), ("PhoneNumber", "0900000002"), ("IsActive", "true")));

        await AssertProblemAsync(response, HttpStatusCode.BadRequest, "Account.EmailTaken");
    }

    [Fact]
    public async Task Edit_my_profile_works_without_avatar_and_replaces_it_when_sent()
    {
        var (account, _) = await Data.CustomerAsync();
        var client = await LoginAsync(account);
        (string, string)[] fields =
        [
            ("Email", account.Email), ("PhoneNumber", "0900000003"), ("Address", "3 Street"),
            ("FullName", "Me"), ("BirthDate", "2000-05-01"), ("Gender", "1")
        ];

        var withoutAvatar = await client.PutAsync("api/Customers/EditMyProfile", Forms.Multipart(fields));
        var withAvatar = await client.PutAsync("api/Customers/EditMyProfile", Forms.Multipart(fields).WithFile("Avatar"));

        Assert.Equal(HttpStatusCode.OK, withoutAvatar.StatusCode);
        Assert.Equal(HttpStatusCode.OK, withAvatar.StatusCode);
        var avatar = await WithDbAsync(db => db.Accounts
            .Where(a => a.AccountId == account.AccountId).Select(a => a.Avatar).SingleAsync());
        Assert.NotEqual("default-avatar.jpg", avatar);
        Assert.True(File.Exists(Path.Combine(Factory.WebRoot, "Image", "AvatarAccount", avatar!)));
    }

    [Fact]
    public async Task Edit_my_profile_rejects_a_fake_image()
    {
        var (account, _) = await Data.CustomerAsync();
        var client = await LoginAsync(account);

        var response = await client.PutAsync("api/Customers/EditMyProfile", Forms.Multipart(
            ("Email", account.Email), ("PhoneNumber", "0900000004"), ("Address", "3 Street"),
            ("FullName", "Me"), ("BirthDate", "2000-05-01"), ("Gender", "1")).WithFile("Avatar", content: Forms.FakePng));

        await AssertValidationErrorAsync(response, "Avatar");
    }
}
