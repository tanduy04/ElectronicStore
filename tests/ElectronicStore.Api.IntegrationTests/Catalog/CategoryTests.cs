using System.Net;
using ElectronicStore.Api.IntegrationTests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Api.IntegrationTests.Catalog;

public class CategoryTests(ApiFactory factory) : IntegrationTest(factory)
{
    [Fact]
    public async Task Staff_can_create_and_update_a_category()
    {
        var client = await LoginAsync((await Data.EmployeeAsync()).Account);

        var created = await client.PostAsync("api/Categories",
            Forms.Multipart(("categoryName", "Tivi"), ("isActive", "true")).WithFile("categoryImage"));
        var id = await WithDbAsync(db => db.Categories.Select(c => c.CategoryId).SingleAsync());
        var updated = await client.PutAsync($"api/Categories/{id}",
            Forms.Multipart(("categoryName", "Smart TV"), ("isActive", "false")));

        Assert.Equal("Category created successfully.", await created.Content.ReadAsStringAsync());
        Assert.Equal("Category updated successfully.", await updated.Content.ReadAsStringAsync());
        var category = await ReadJsonAsync(await Client.GetAsync($"api/Categories/{id}"));
        Assert.Equal("Smart TV", category.GetProperty("categoryName").GetString());
        Assert.False(category.GetProperty("isActive").GetBoolean());
        Assert.StartsWith("http://test/Image/Category/", category.GetProperty("imageUrl").GetString());
    }

    [Fact]
    public async Task Search_links_to_the_category_image_folder()
    {
        await Data.CategoryAsync("Tivi");

        var response = await Client.GetAsync("api/Categories/search?name=Tiv");

        var category = (await ReadJsonAsync(response)).EnumerateArray().Single();
        Assert.Equal("http://test/Image/Category/category.png", category.GetProperty("imageUrl").GetString());
    }

    [Fact]
    public async Task Category_with_products_cannot_be_deleted()
    {
        var product = await Data.ProductAsync();
        var client = await LoginAsync((await Data.EmployeeAsync()).Account);

        var response = await client.DeleteAsync($"api/Categories/{product.CategoryId}");

        await AssertProblemAsync(response, HttpStatusCode.BadRequest, "Category.HasProducts");
    }

    [Fact]
    public async Task Deleting_an_empty_category_hides_it()
    {
        var category = await Data.CategoryAsync();
        var client = await LoginAsync((await Data.EmployeeAsync()).Account);

        var response = await client.DeleteAsync($"api/Categories/{category.CategoryId}");

        Assert.Equal("Category deleted successfully.", await response.Content.ReadAsStringAsync());
        await AssertProblemAsync(
            await Client.GetAsync($"api/Categories/{category.CategoryId}"), HttpStatusCode.NotFound, "Category.NotFound");
    }
}
