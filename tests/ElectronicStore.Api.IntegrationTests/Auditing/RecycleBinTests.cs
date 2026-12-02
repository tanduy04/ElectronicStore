using System.Net;
using ElectronicStore.Api.IntegrationTests.Infrastructure;
using ElectronicStore.Domain.Entities;
using ElectronicStore.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Api.IntegrationTests.Auditing;

public class RecycleBinTests(ApiFactory factory) : IntegrationTest(factory)
{
    [Fact]
    public async Task Admin_lists_and_restores_a_deleted_record()
    {
        var brand = await Data.BrandAsync("Deleted Brand");
        var (adminAccount, _) = await Data.AdminAsync();
        var admin = await LoginAsync(adminAccount);
        await admin.DeleteAsync($"api/Brands/{brand.BrandId}");

        var list = await ReadJsonAsync(await admin.GetAsync("api/recycle-bin/brands"));
        var restore = await admin.PostAsync($"api/recycle-bin/brands/{brand.BrandId}/restore", null);

        var record = Assert.Single(list.GetProperty("items").EnumerateArray());
        Assert.Equal(brand.BrandId, record.GetProperty("id").GetInt32());
        Assert.Equal("Deleted Brand", record.GetProperty("name").GetString());
        Assert.Equal(adminAccount.Username, record.GetProperty("deletedByUsername").GetString());
        Assert.Equal(HttpStatusCode.NoContent, restore.StatusCode);
        Assert.True(await WithDbAsync(db => db.Brands.AnyAsync(b => b.BrandId == brand.BrandId)));
        Assert.True(await WithDbAsync(db => db.AuditLogs.AnyAsync(l =>
            l.EntityName == nameof(Brand) && l.EntityId == brand.BrandId.ToString() && l.Action == AuditAction.Restore)));
    }

    [Fact]
    public async Task Product_comes_back_only_after_its_category()
    {
        var category = await Data.CategoryAsync();
        var product = await Data.ProductAsync(categoryId: category.CategoryId);
        var admin = await LoginAsync((await Data.AdminAsync()).Account);
        await admin.DeleteAsync($"api/Products/{product.ProductId}");
        await admin.DeleteAsync($"api/Categories/{category.CategoryId}");

        var blocked = await admin.PostAsync($"api/recycle-bin/products/{product.ProductId}/restore", null);
        var problem = await ReadJsonAsync(blocked);
        await admin.PostAsync($"api/recycle-bin/categories/{category.CategoryId}/restore", null);
        var restored = await admin.PostAsync($"api/recycle-bin/products/{product.ProductId}/restore", null);

        Assert.Equal(HttpStatusCode.Conflict, blocked.StatusCode);
        Assert.Equal("RecycleBin.ParentDeleted", problem.GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NoContent, restored.StatusCode);
    }

    [Fact]
    public async Task Unknown_bins_and_records_are_not_found()
    {
        var admin = await LoginAsync((await Data.AdminAsync()).Account);

        var unknownBin = await admin.GetAsync("api/recycle-bin/orders");
        var unknownRecord = await admin.PostAsync("api/recycle-bin/brands/999/restore", null);

        Assert.Equal(HttpStatusCode.NotFound, unknownBin.StatusCode);
        Assert.Equal("application/problem+json", unknownBin.Content.Headers.ContentType?.MediaType);
        Assert.Equal(HttpStatusCode.NotFound, unknownRecord.StatusCode);
    }

    [Fact]
    public async Task Recycle_bin_is_admin_only()
    {
        var employee = await LoginAsync((await Data.EmployeeAsync()).Account);

        var response = await employee.GetAsync("api/recycle-bin");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
