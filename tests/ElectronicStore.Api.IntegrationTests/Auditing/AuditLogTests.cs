using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ElectronicStore.Api.IntegrationTests.Infrastructure;
using ElectronicStore.Domain.Constants;
using ElectronicStore.Domain.Entities;
using ElectronicStore.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Api.IntegrationTests.Auditing;

public class AuditLogTests(ApiFactory factory) : IntegrationTest(factory)
{
    [Fact]
    public async Task Create_update_and_delete_are_logged_with_the_user_and_the_changed_values()
    {
        var (staff, _) = await Data.EmployeeAsync();
        var client = await LoginAsync(staff);

        await client.PostAsync("api/Supplier", SupplierForm("Supplier A"));
        var supplierId = await WithDbAsync(db => db.Suppliers.Select(s => s.SupplierId).SingleAsync());
        await client.PutAsync($"api/Supplier/{supplierId}", SupplierForm("Supplier B"));
        await client.DeleteAsync($"api/Supplier/{supplierId}");

        var logs = await LogsAsync(nameof(Supplier), supplierId.ToString());
        Assert.Equal([AuditAction.Create, AuditAction.Update, AuditAction.SoftDelete], logs.Select(l => l.Action));
        Assert.All(logs, log => Assert.Equal(staff.AccountId, log.UserId));
        Assert.All(logs, log => Assert.False(string.IsNullOrEmpty(log.TraceId)));
        Assert.Contains("\"SupplierName\":\"Supplier A\"", logs[0].NewValues);
        Assert.Equal("[\"SupplierName\"]", logs[1].ChangedColumns);
        Assert.Equal("{\"SupplierName\":\"Supplier A\"}", logs[1].OldValues);
        Assert.Equal("{\"SupplierName\":\"Supplier B\"}", logs[1].NewValues);

        var supplier = await WithDbAsync(db => db.Suppliers.IgnoreQueryFilters().SingleAsync());
        Assert.Equal(staff.AccountId, supplier.CreatedBy);
        Assert.Equal(staff.AccountId, supplier.UpdatedBy);
        Assert.NotNull(supplier.UpdatedAt);
    }

    [Fact]
    public async Task Secrets_and_short_lived_records_are_not_logged()
    {
        var account = await Data.AccountAsync(RoleNames.Customer);
        await LoginAsync(account);

        var accountLog = (await LogsAsync(nameof(Account), account.AccountId.ToString())).Single();
        Assert.DoesNotContain(nameof(Account.PasswordHash), accountLog.NewValues);
        Assert.DoesNotContain(account.PasswordHash, accountLog.NewValues);
        Assert.False(await WithDbAsync(db => db.AuditLogs.AnyAsync(l => l.EntityName == nameof(AccountToken))));
    }

    [Fact]
    public async Task Hard_delete_keeps_the_old_values()
    {
        var product = await Data.ProductAsync();
        var item = await Data.FlashSaleAsync(product.ProductId, salePrice: 500_000);

        var staff = await LoginAsync((await Data.EmployeeAsync()).Account);
        await staff.DeleteAsync($"api/FlashSale/delete-flashsale-item?id={item.ItemId}");

        var log = (await LogsAsync(nameof(FlashSaleItem), item.ItemId.ToString())).Last();
        Assert.Equal(AuditAction.Delete, log.Action);
        Assert.Contains("\"SellPrice\":500000", log.OldValues);
        Assert.Null(log.NewValues);
    }

    [Fact]
    public async Task A_failed_save_leaves_no_log_entry()
    {
        await Data.VoucherAsync("FIRST");
        await using var rejected = await Factory.RejectInsertsAsync("Voucher");
        var admin = await LoginAsync((await Data.AdminAsync()).Account);

        var response = await admin.PostAsJsonAsync("api/Voucher", new
        {
            voucherCode = "REJECTED",
            voucherName = "Rejected",
            discountType = "amount",
            discountValue = 1000,
            quantity = 1,
            startDate = DateTime.Now,
            endDate = DateTime.Now.AddDays(1),
            isActive = true
        });

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal(1, await WithDbAsync(db => db.AuditLogs.CountAsync(l => l.EntityName == nameof(Voucher))));
    }

    [Fact]
    public async Task Admin_reads_the_history_of_one_record()
    {
        var supplier = await Data.SupplierAsync("Supplier A");
        var (adminAccount, _) = await Data.AdminAsync();
        var admin = await LoginAsync(adminAccount);
        await admin.PutAsync($"api/Supplier/{supplier.SupplierId}", SupplierForm("Supplier B"));

        var response = await admin.GetAsync($"api/audit-logs?entityName=Supplier&entityId={supplier.SupplierId}");
        var body = await ReadJsonAsync(response);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(2, body.GetProperty("totalCount").GetInt32());
        var latest = body.GetProperty("items")[0];
        Assert.Equal("Update", latest.GetProperty("action").GetString());
        Assert.Equal(adminAccount.Username, latest.GetProperty("username").GetString());
        Assert.Equal("Supplier B", latest.GetProperty("newValues").GetProperty("SupplierName").GetString());
        Assert.Equal(JsonValueKind.Array, latest.GetProperty("changedColumns").ValueKind);
    }

    [Fact]
    public async Task History_is_admin_only_and_validates_paging()
    {
        var employee = await LoginAsync((await Data.EmployeeAsync()).Account);
        var admin = await LoginAsync((await Data.AdminAsync()).Account);

        var forbidden = await employee.GetAsync("api/audit-logs");
        var invalid = await admin.GetAsync("api/audit-logs?pageSize=1000");

        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
    }

    private static FormUrlEncodedContent SupplierForm(string name) => new(new Dictionary<string, string>
    {
        ["supplierName"] = name,
        ["supplierPhone"] = "0280000000",
        ["supplierAddress"] = "HCMC"
    });

    private Task<List<AuditLog>> LogsAsync(string entityName, string entityId) => WithDbAsync(db => db.AuditLogs
        .Where(l => l.EntityName == entityName && l.EntityId == entityId)
        .OrderBy(l => l.AuditLogId)
        .ToListAsync());
}
