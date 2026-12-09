using ElectronicStore.Api.IntegrationTests.Infrastructure;
using Microsoft.Data.SqlClient;

namespace ElectronicStore.Api.IntegrationTests.Caching;

/// <summary>Catalogue reads come from the cache; changes made through the API drop what they affect.</summary>
public class CachingTests(ApiFactory factory) : IntegrationTest(factory)
{
    /// <summary>Changes a brand behind the API's back, so only a cache miss can see it.</summary>
    private async Task RenameBrandInDatabaseAsync(int brandId, string name)
    {
        await using var connection = new SqlConnection(Factory.ConnectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand("UPDATE Brands SET BrandName = @name WHERE BrandID = @id", connection);
        command.Parameters.AddWithValue("@name", name);
        command.Parameters.AddWithValue("@id", brandId);
        await command.ExecuteNonQueryAsync();
    }

    private async Task<string?> FirstBrandNameAsync() =>
        (await ReadJsonAsync(await Client.GetAsync("api/Brands")))[0].GetProperty("brandName").GetString();

    [Fact]
    public async Task A_repeated_read_is_served_from_the_cache()
    {
        var brand = await Data.BrandAsync("Samsung");
        await FirstBrandNameAsync();

        await RenameBrandInDatabaseAsync(brand.BrandId, "Changed behind the API");

        Assert.Equal("Samsung", await FirstBrandNameAsync());
    }

    [Fact]
    public async Task A_change_made_through_the_api_is_seen_at_once()
    {
        var brand = await Data.BrandAsync("Samsung");
        var staff = await LoginAsync((await Data.EmployeeAsync()).Account);
        await FirstBrandNameAsync();

        var response = await staff.PutAsync($"api/Brands/{brand.BrandId}", Forms.Multipart(("brandName", "Samsung Vina")));

        Assert.True(response.IsSuccessStatusCode);
        Assert.Equal("Samsung Vina", await FirstBrandNameAsync());
    }

    [Fact]
    public async Task Renaming_a_brand_also_refreshes_the_products_showing_it()
    {
        var product = await Data.ProductAsync();
        var staff = await LoginAsync((await Data.EmployeeAsync()).Account);
        await ReadJsonAsync(await Client.GetAsync($"api/Products/{product.ProductId}"));

        await staff.PutAsync($"api/Brands/{product.BrandId}", Forms.Multipart(("brandName", "Renamed brand")));
        var detail = await ReadJsonAsync(await Client.GetAsync($"api/Products/{product.ProductId}"));

        Assert.Equal("Renamed brand", detail.GetProperty("brandName").GetString());
    }

    [Fact]
    public async Task Customers_never_get_the_cost_price_cached_for_staff()
    {
        var product = await Data.ProductAsync(costPrice: 650_000);
        var staff = await LoginAsync((await Data.EmployeeAsync()).Account);

        var asStaff = await ReadJsonAsync(await staff.GetAsync($"api/Products/{product.ProductId}"));
        var anonymous = await ReadJsonAsync(await Client.GetAsync($"api/Products/{product.ProductId}"));
        var staffList = await ReadJsonAsync(await staff.GetAsync("api/Products/GetAll"));
        var anonymousList = await ReadJsonAsync(await Client.GetAsync("api/Products/GetAll"));

        Assert.Equal(650_000, asStaff.GetProperty("costPrice").GetDecimal());
        Assert.Equal(650_000, staffList.GetProperty("items")[0].GetProperty("costPrice").GetDecimal());
        Assert.False(anonymous.TryGetProperty("costPrice", out _));
        Assert.False(anonymousList.GetProperty("items")[0].TryGetProperty("costPrice", out _));
    }
}
