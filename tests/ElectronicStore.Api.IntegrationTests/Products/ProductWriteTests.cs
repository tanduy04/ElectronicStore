using System.Net;
using ElectronicStore.Api.IntegrationTests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Api.IntegrationTests.Products;

public class ProductWriteTests(ApiFactory factory) : IntegrationTest(factory)
{
    private string ProductFolder => Path.Combine(Factory.WebRoot, "Image", "Product");

    [Fact]
    public async Task Staff_can_create_a_product_with_main_and_sub_images()
    {
        var (categoryId, brandId, supplierId) = await ReferencesAsync();
        var client = await StaffAsync();

        var response = await client.PostAsync("api/Products",
            Form(categoryId, brandId, supplierId, originalPrice: "0")
                .WithFile("mainImage", "main.png")
                .WithFile("subImages", "a.png")
                .WithFile("subImages", "b.png"));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await ReadJsonAsync(response);
        Assert.Equal("Product created successfully", body.GetProperty("message").GetString());
        var productId = body.GetProperty("productId").GetInt32();
        var product = await WithDbAsync(db => db.Products.Include(p => p.ProductImages).SingleAsync());
        Assert.Equal(productId, product.ProductId);
        Assert.Equal("Tivi Sony", product.ProductName);
        Assert.Equal(15_000_000, product.OriginalPrice);
        Assert.Equal(3, product.ProductImages.Count);
        Assert.All(product.ProductImages, i => Assert.True(File.Exists(Path.Combine(ProductFolder, i.UrlProductImage))));

        var detail = await ReadJsonAsync(await client.GetAsync($"api/Products/{productId}"));
        Assert.Equal("55 inch", detail.GetProperty("description").GetProperty("Kích thước").GetString());
        Assert.Equal(2, detail.GetProperty("subImages").GetArrayLength());
    }

    [Fact]
    public async Task Update_replaces_only_the_images_that_are_sent()
    {
        var (categoryId, brandId, supplierId) = await ReferencesAsync();
        var client = await StaffAsync();
        await client.PostAsync("api/Products",
            Form(categoryId, brandId, supplierId).WithFile("mainImage").WithFile("subImages").WithFile("subImages"));
        var before = await WithDbAsync(db => db.ProductImages.AsNoTracking().ToListAsync());
        var productId = before[0].ProductId;

        var response = await client.PutAsync($"api/Products/{productId}",
            Form(categoryId, brandId, supplierId, name: "Tivi Sony 2026").WithFile("subImages", "new.png"));

        Assert.Equal("Product updated successfully.", await response.Content.ReadAsStringAsync());
        var after = await WithDbAsync(db => db.ProductImages.AsNoTracking().ToListAsync());
        var oldMain = before.Single(i => i.ImageMain);
        Assert.Equal(oldMain.UrlProductImage, after.Single(i => i.ImageMain).UrlProductImage);
        Assert.Single(after, i => !i.ImageMain);
        Assert.All(before.Where(i => !i.ImageMain), old => Assert.False(File.Exists(Path.Combine(ProductFolder, old.UrlProductImage))));
        Assert.True(File.Exists(Path.Combine(ProductFolder, after.Single(i => !i.ImageMain).UrlProductImage)));
        Assert.Equal("Tivi Sony 2026", (await WithDbAsync(db => db.Products.SingleAsync())).ProductName);
    }

    [Fact]
    public async Task Invalid_products_are_rejected_before_anything_is_stored()
    {
        var (categoryId, brandId, supplierId) = await ReferencesAsync();
        var client = await StaffAsync();

        var noDescription = await client.PostAsync("api/Products",
            Form(categoryId, brandId, supplierId, description: "chỉ có chữ").WithFile("mainImage"));
        var fakeSubImage = await client.PostAsync("api/Products",
            Form(categoryId, brandId, supplierId).WithFile("mainImage").WithFile("subImages", "x.png", Forms.FakePng));
        var unknownBrand = await client.PostAsync("api/Products",
            Form(categoryId, brandId + 100, supplierId).WithFile("mainImage"));

        await AssertValidationErrorAsync(noDescription, "Description");
        await AssertValidationErrorAsync(fakeSubImage, "SubImages[0]");
        await AssertProblemAsync(unknownBrand, HttpStatusCode.BadRequest, "Product.BrandNotFound");
        Assert.False(await WithDbAsync(db => db.Products.IgnoreQueryFilters().AnyAsync()));
        Assert.False(Directory.Exists(ProductFolder) && Directory.EnumerateFiles(ProductFolder).Any());
    }

    [Fact]
    public async Task Purchased_product_cannot_be_deleted()
    {
        var (_, customer) = await Data.CustomerAsync();
        var product = await Data.ProductAsync();
        await Data.OrderAsync(customer.CustomerId, product, quantity: 1);
        var client = await StaffAsync();

        var response = await client.DeleteAsync($"api/Products/{product.ProductId}");

        var problem = await AssertProblemAsync(response, HttpStatusCode.BadRequest, "Product.Purchased");
        Assert.Equal("This product has been purchased and cannot be deleted.", problem.GetProperty("detail").GetString());
    }

    [Fact]
    public async Task Customers_cannot_change_products()
    {
        var product = await Data.ProductAsync();
        var (account, _) = await Data.CustomerAsync();
        var customer = await LoginAsync(account);

        var response = await customer.DeleteAsync($"api/Products/{product.ProductId}");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    private async Task<HttpClient> StaffAsync() => await LoginAsync((await Data.EmployeeAsync()).Account);

    private async Task<(int CategoryId, int BrandId, int SupplierId)> ReferencesAsync() => (
        (await Data.CategoryAsync()).CategoryId,
        (await Data.BrandAsync()).BrandId,
        (await Data.SupplierAsync()).SupplierId);

    private static MultipartFormDataContent Form(
        int categoryId,
        int brandId,
        int supplierId,
        string name = "Tivi Sony",
        string description = "Kích thước: 55 inch\nĐộ phân giải: 4K",
        string originalPrice = "16000000") => Forms.Multipart(
        ("productName", name),
        ("description", description),
        ("maintenance", "24"),
        ("costPrice", "12000000"),
        ("originalPrice", originalPrice),
        ("sellPrice", "15000000"),
        ("stockQuantity", "5"),
        ("categoryID", categoryId.ToString()),
        ("brandID", brandId.ToString()),
        ("supplierID", supplierId.ToString()),
        ("manufactureYear", "2026"),
        ("isActive", "true"));
}
