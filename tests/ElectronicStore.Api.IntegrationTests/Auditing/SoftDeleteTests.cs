using System.Net;
using ElectronicStore.Api.IntegrationTests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Api.IntegrationTests.Auditing;

public class SoftDeleteTests(ApiFactory factory) : IntegrationTest(factory)
{
    [Fact]
    public async Task Deleting_a_brand_hides_it_and_records_who_deleted_it()
    {
        var brand = await Data.BrandAsync();
        var (staff, _) = await Data.EmployeeAsync();
        var client = await LoginAsync(staff);

        var response = await client.DeleteAsync($"api/Brands/{brand.BrandId}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.False(await WithDbAsync(db => db.Brands.AnyAsync(b => b.BrandId == brand.BrandId)));
        var deleted = await WithDbAsync(db => db.Brands.IgnoreQueryFilters().SingleAsync(b => b.BrandId == brand.BrandId));
        Assert.True(deleted.IsDeleted);
        Assert.NotNull(deleted.DeletedAt);
        Assert.Equal(staff.AccountId, deleted.DeletedBy);
    }

    [Fact]
    public async Task Deleting_a_product_keeps_its_images_for_a_restore()
    {
        var product = await Data.ProductAsync();
        var client = await LoginAsync((await Data.EmployeeAsync()).Account);

        var response = await client.DeleteAsync($"api/Products/{product.ProductId}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.False(await WithDbAsync(db => db.Products.AnyAsync()));
        Assert.Equal(1, await WithDbAsync(db => db.ProductImages.CountAsync(i => i.ProductId == product.ProductId)));
    }

    [Fact]
    public async Task Items_of_a_deleted_flash_sale_are_hidden_until_it_is_restored()
    {
        var product = await Data.ProductAsync();
        var item = await Data.FlashSaleAsync(product.ProductId, salePrice: 500_000);
        var flashSaleId = await WithDbAsync(db => db.FlashSaleItems.Where(i => i.ItemId == item.ItemId).Select(i => i.FlashSaleId).SingleAsync());
        var admin = await LoginAsync((await Data.AdminAsync()).Account);

        await Client.DeleteAsync($"api/FlashSale?id={flashSaleId}");
        var hiddenItems = await WithDbAsync(db => db.FlashSaleItems.CountAsync());
        var restored = await admin.PostAsync($"api/recycle-bin/flash-sales/{flashSaleId}/restore", null);

        Assert.Equal(0, hiddenItems);
        Assert.Equal(HttpStatusCode.NoContent, restored.StatusCode);
        Assert.Equal(1, await WithDbAsync(db => db.FlashSaleItems.CountAsync()));
    }

    [Fact]
    public async Task Supplier_with_products_cannot_be_deleted()
    {
        var supplier = await Data.SupplierAsync();
        await Data.ProductAsync(supplierId: supplier.SupplierId);
        var client = await LoginAsync((await Data.EmployeeAsync()).Account);

        var response = await client.DeleteAsync($"api/Supplier/{supplier.SupplierId}");

        await AssertProblemAsync(response, HttpStatusCode.BadRequest, "Supplier.HasProducts");
        Assert.True(await WithDbAsync(db => db.Suppliers.AnyAsync()));
    }

    [Fact]
    public async Task Import_history_still_shows_a_deleted_supplier()
    {
        var supplier = await Data.SupplierAsync("Old Supplier");
        var (staff, employee) = await Data.EmployeeAsync();
        var import = await Data.ImportAsync(supplier.SupplierId, employee.EmployeeId, totalAmount: 1_000_000);
        var client = await LoginAsync(staff);
        await client.DeleteAsync($"api/Supplier/{supplier.SupplierId}");

        var response = await client.GetAsync($"api/Import/{import.ImportCode}");
        var body = await ReadJsonAsync(response);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Old Supplier", body.GetProperty("supplierName").GetString());
    }
}
