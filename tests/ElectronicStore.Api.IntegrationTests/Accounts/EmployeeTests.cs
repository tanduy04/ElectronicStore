using System.Net;
using System.Net.Http.Json;
using ElectronicStore.Api.IntegrationTests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Api.IntegrationTests.Accounts;

public class EmployeeTests(ApiFactory factory) : IntegrationTest(factory)
{
    private static object NewEmployee(string username = "newstaff01", string phone = "0866000111") => new
    {
        fullName = "New Staff",
        birthDate = "1998-02-03",
        address = "HCMC",
        position = "Sales",
        salary = 9_000_000,
        hireDate = "2026-01-01",
        isActive = true,
        username,
        email = $"{username}@test.local",
        phoneNumber = phone
    };

    [Fact]
    public async Task Creating_an_employee_requires_an_admin()
    {
        var (staff, _) = await Data.EmployeeAsync();
        var employeeClient = await LoginAsync(staff);

        var anonymous = await Client.PostAsJsonAsync("api/Employee", NewEmployee());
        var employee = await employeeClient.PostAsJsonAsync("api/Employee", NewEmployee());

        Assert.Equal(HttpStatusCode.Unauthorized, anonymous.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, employee.StatusCode);
    }

    [Fact]
    public async Task Admin_creates_an_employee_who_gets_a_random_password_by_email()
    {
        var (admin, _) = await Data.AdminAsync();
        var client = await LoginAsync(admin);

        var response = await client.PostAsJsonAsync("api/Employee", NewEmployee());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await ReadJsonAsync(response);
        Assert.Equal("Add new employee success", body.GetProperty("message").GetString());
        var employeeId = body.GetProperty("employeeID").GetInt32();
        Assert.True(await WithDbAsync(db => db.Employees.AnyAsync(e => e.EmployeeId == employeeId)));

        var email = Assert.Single(Factory.Emails.Sent);
        Assert.Equal(("NewPassword", "newstaff01@test.local"), (email.Kind, email.To));
        Assert.NotEqual("newstaff01", email.Detail);
        await LoginAsync("newstaff01", email.Detail);
    }

    [Fact]
    public async Task Creating_an_employee_with_a_taken_email_returns_400()
    {
        var (admin, _) = await Data.AdminAsync();
        var client = await LoginAsync(admin);

        var response = await client.PostAsJsonAsync("api/Employee", NewEmployee(username: admin.Username));

        await AssertProblemAsync(response, HttpStatusCode.BadRequest, "Account.EmailTaken");
        Assert.Empty(Factory.Emails.Sent);
    }

    [Fact]
    public async Task Admin_lists_and_searches_employees()
    {
        var (admin, adminEmployee) = await Data.AdminAsync();
        var (_, staff) = await Data.EmployeeAsync();
        var client = await LoginAsync(admin);

        var page = await ReadJsonAsync(await client.GetAsync("api/Employee"));
        var found = await ReadJsonAsync(await client.GetAsync($"api/Employee/search?phone={staff.Phone![2..]}"));
        var missing = await client.GetAsync("api/Employee/search?phone=1111111");

        Assert.Equal(2, page.GetProperty("totalItems").GetInt32());
        Assert.Equal(staff.EmployeeId, page.GetProperty("data")[0].GetProperty("employeeId").GetInt32());
        Assert.Equal(adminEmployee.EmployeeId, page.GetProperty("data")[1].GetProperty("employeeId").GetInt32());
        Assert.Equal(staff.EmployeeId, Assert.Single(found.EnumerateArray()).GetProperty("employeeId").GetInt32());
        await AssertProblemAsync(missing, HttpStatusCode.NotFound, "Employee.NoMatch");
    }

    [Fact]
    public async Task Admin_updates_job_and_deactivates_the_account()
    {
        var (admin, _) = await Data.AdminAsync();
        var (_, staff) = await Data.EmployeeAsync();
        var client = await LoginAsync(admin);

        var response = await client.PutAsync($"api/Employee/{staff.EmployeeId}", Forms.Multipart(
            ("Email", "moved@test.local"), ("PhoneNumber", "0866000222"), ("Position", "Manager"),
            ("Salary", "20000000"), ("HireDate", "2025-06-01"), ("IsActive", "false"), ("FullName", "Promoted")));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var stored = await WithDbAsync(db => db.Employees.Include(e => e.Account)
            .SingleAsync(e => e.EmployeeId == staff.EmployeeId));
        Assert.Equal(("Manager", 20_000_000m, "Promoted"), (stored.Position, stored.Salary, stored.FullName));
        Assert.Equal("moved@test.local", stored.Account.Email);
        Assert.False(stored.Account.IsActive);
    }

    [Fact]
    public async Task Edit_my_profile_updates_the_callers_own_record()
    {
        // Employee ids and account ids differ here, which the old lookup by account id got wrong.
        await Data.CustomerAsync();
        var (account, employee) = await Data.EmployeeAsync();
        Assert.NotEqual(account.AccountId, employee.EmployeeId);
        var client = await LoginAsync(account);

        var response = await client.PutAsync("api/Employee/EditMyProfile", Forms.Multipart(
            ("Email", account.Email), ("PhoneNumber", "0866000333"), ("FullName", "Renamed"),
            ("Address", "Hanoi"), ("BirthDate", "1990-09-09")));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var stored = await WithDbAsync(db => db.Employees.SingleAsync(e => e.EmployeeId == employee.EmployeeId));
        Assert.Equal(("Renamed", "0866000333", "Hanoi"), (stored.FullName, stored.Phone, stored.Address));
    }
}
