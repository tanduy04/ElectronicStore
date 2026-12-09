using System.Net;
using ElectronicStore.Api.IntegrationTests.Infrastructure;

namespace ElectronicStore.Api.IntegrationTests.Maintenance;

public class BackupTests(ApiFactory factory) : IntegrationTest(factory)
{
    [Fact]
    public async Task Admin_backs_the_database_up_through_sql_server()
    {
        var admin = await LoginAsync((await Data.AdminAsync()).Account);

        var response = await admin.PostAsync("api/Backup/start", null);
        var message = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Matches(@"ElectronicStoreTests-\d{8}-\d{6}\.bak", message);
    }

    [Fact]
    public async Task Only_admins_may_start_a_backup()
    {
        var (employee, _) = await Data.EmployeeAsync();

        Assert.Equal(HttpStatusCode.Unauthorized, (await Client.PostAsync("api/Backup/start", null)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await (await LoginAsync(employee)).PostAsync("api/Backup/start", null)).StatusCode);
    }
}
