using System.Net;
using ElectronicStore.Api.IntegrationTests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Api.IntegrationTests.Catalog;

public class BrandTests(ApiFactory factory) : IntegrationTest(factory)
{
    private string BrandFolder => Path.Combine(Factory.WebRoot, "Image", "Brand");

    [Fact]
    public async Task Staff_can_create_a_brand_whose_logo_gets_a_fresh_file_name()
    {
        var client = await LoginAsync((await Data.EmployeeAsync()).Account);

        var response = await client.PostAsync("api/Brands",
            Forms.Multipart(("brandName", " Sony "), ("isActive", "true")).WithFile("brandImage", "../../sony.PNG"));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Brand created successfully.", await response.Content.ReadAsStringAsync());
        var brand = await WithDbAsync(db => db.Brands.SingleAsync());
        Assert.Equal("Sony", brand.BrandName);
        Assert.Matches("^[0-9a-f]{32}\\.png$", brand.BrandImage);
        Assert.True(File.Exists(Path.Combine(BrandFolder, brand.BrandImage!)));

        var listed = (await ReadJsonAsync(await Client.GetAsync("api/Brands"))).EnumerateArray().Single();
        Assert.Equal($"http://test/Image/Brand/{brand.BrandImage}", listed.GetProperty("imageUrl").GetString());
        Assert.True(listed.GetProperty("isActive").GetBoolean());
    }

    [Fact]
    public async Task A_text_file_named_like_an_image_is_rejected_and_not_stored()
    {
        var client = await LoginAsync((await Data.EmployeeAsync()).Account);

        var response = await client.PostAsync("api/Brands",
            Forms.Multipart(("brandName", "Sony")).WithFile("brandImage", "logo.png", Forms.FakePng));

        await AssertValidationErrorAsync(response, "Image");
        Assert.False(await WithDbAsync(db => db.Brands.AnyAsync()));
        Assert.False(Directory.Exists(BrandFolder) && Directory.EnumerateFiles(BrandFolder).Any());
    }

    [Fact]
    public async Task Creating_a_brand_needs_a_name_and_a_logo()
    {
        var client = await LoginAsync((await Data.EmployeeAsync()).Account);

        var response = await client.PostAsync("api/Brands", Forms.Multipart(("isActive", "true")));

        await AssertValidationErrorAsync(response, "BrandName", "Image");
    }

    [Fact]
    public async Task Updating_the_logo_removes_the_old_file()
    {
        var client = await LoginAsync((await Data.EmployeeAsync()).Account);
        await client.PostAsync("api/Brands", Forms.Multipart(("brandName", "Sony")).WithFile("brandImage"));
        var created = await WithDbAsync(db => db.Brands.SingleAsync());

        var response = await client.PutAsync($"api/Brands/{created.BrandId}",
            Forms.Multipart(("brandName", "Sony Group"), ("isActive", "false")).WithFile("brandImage"));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Brand updated successfully.", await response.Content.ReadAsStringAsync());
        var updated = await WithDbAsync(db => db.Brands.SingleAsync());
        Assert.Equal("Sony Group", updated.BrandName);
        Assert.False(updated.IsActive);
        Assert.NotEqual(created.BrandImage, updated.BrandImage);
        Assert.False(File.Exists(Path.Combine(BrandFolder, created.BrandImage!)));
        Assert.True(File.Exists(Path.Combine(BrandFolder, updated.BrandImage!)));
    }

    [Fact]
    public async Task Updating_without_a_logo_keeps_the_current_one()
    {
        var brand = await Data.BrandAsync();
        var client = await LoginAsync((await Data.EmployeeAsync()).Account);

        var response = await client.PutAsync($"api/Brands/{brand.BrandId}", Forms.Multipart(("brandName", "Renamed")));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("brand.png", (await WithDbAsync(db => db.Brands.SingleAsync())).BrandImage);
    }

    [Fact]
    public async Task Unknown_brand_is_a_not_found_problem()
    {
        var client = await LoginAsync((await Data.EmployeeAsync()).Account);

        var get = await Client.GetAsync("api/Brands/999");
        var update = await client.PutAsync("api/Brands/999", Forms.Multipart(("brandName", "X")));
        var delete = await client.DeleteAsync("api/Brands/999");

        var problem = await AssertProblemAsync(get, HttpStatusCode.NotFound, "Brand.NotFound");
        Assert.Equal("Brand not found.", problem.GetProperty("detail").GetString());
        await AssertProblemAsync(update, HttpStatusCode.NotFound, "Brand.NotFound");
        await AssertProblemAsync(delete, HttpStatusCode.NotFound, "Brand.NotFound");
    }

    [Fact]
    public async Task Brand_with_products_cannot_be_deleted()
    {
        var product = await Data.ProductAsync();
        var client = await LoginAsync((await Data.EmployeeAsync()).Account);

        var response = await client.DeleteAsync($"api/Brands/{product.BrandId}");

        var problem = await AssertProblemAsync(response, HttpStatusCode.BadRequest, "Brand.HasProducts");
        Assert.Equal("Cannot delete brand because there are products associated with it.",
            problem.GetProperty("detail").GetString());
    }

    [Fact]
    public async Task Writes_need_a_staff_login()
    {
        var brand = await Data.BrandAsync();

        var create = await Client.PostAsync("api/Brands", Forms.Multipart(("brandName", "X")).WithFile("brandImage"));
        var delete = await Client.DeleteAsync($"api/Brands/{brand.BrandId}");

        Assert.Equal(HttpStatusCode.Unauthorized, create.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, delete.StatusCode);
    }

    [Fact]
    public async Task Search_matches_part_of_the_name()
    {
        await Data.BrandAsync("Samsung");
        await Data.BrandAsync("Sony");

        var found = await Client.GetAsync("api/Brands/search?name=sung");
        var none = await Client.GetAsync("api/Brands/search?name=Panasonic");
        var blank = await Client.GetAsync("api/Brands/search?name=");

        Assert.Equal("Samsung", (await ReadJsonAsync(found)).EnumerateArray().Single().GetProperty("brandName").GetString());
        await AssertProblemAsync(none, HttpStatusCode.NotFound, "Brand.NoMatch");
        await AssertValidationErrorAsync(blank, "Name");
    }

    [Fact]
    public async Task Brands_of_a_category_are_those_with_products_in_it()
    {
        var tv = await Data.CategoryAsync();
        var fridge = await Data.CategoryAsync();
        var sony = await Data.BrandAsync("Sony");
        var lg = await Data.BrandAsync("LG");
        await Data.ProductAsync(categoryId: tv.CategoryId, brandId: sony.BrandId);
        await Data.ProductAsync(categoryId: tv.CategoryId, brandId: sony.BrandId);
        await Data.ProductAsync(categoryId: fridge.CategoryId, brandId: lg.BrandId);

        var inCategory = await ReadJsonAsync(await Client.GetAsync($"api/Brands/get-by-categoryId/{tv.CategoryId}"));
        var all = await ReadJsonAsync(await Client.GetAsync("api/Brands/get-by-categoryId/0"));

        Assert.Equal(["Sony"], inCategory.EnumerateArray().Select(b => b.GetProperty("brandName").GetString()));
        Assert.Equal(2, all.GetArrayLength());
    }
}
