using System.Net;
using ElectronicStore.Api.IntegrationTests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Api.IntegrationTests.Catalog;

public class BannerTests(ApiFactory factory) : IntegrationTest(factory)
{
    private string BannerFolder => Path.Combine(Factory.WebRoot, "Image", "Banner");

    [Fact]
    public async Task Creating_a_banner_returns_it_with_the_full_image_url()
    {
        var client = await LoginAsync((await Data.EmployeeAsync()).Account);

        var response = await client.PostAsync("api/Banner",
            Forms.Multipart(("bannerName", "Điều hoà")).WithFile("imageFile", "dieu_hoa.png"));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var banner = await ReadJsonAsync(response);
        var stored = await WithDbAsync(db => db.Banners.SingleAsync());
        Assert.Equal(stored.BannerId, banner.GetProperty("bannerId").GetInt32());
        Assert.Equal("Điều hoà", banner.GetProperty("bannerName").GetString());
        Assert.Equal($"http://test/Image/Banner/{stored.ImageUrl}", banner.GetProperty("imageUrl").GetString());
        Assert.True(File.Exists(Path.Combine(BannerFolder, stored.ImageUrl!)));
    }

    [Fact]
    public async Task Updating_the_image_points_the_banner_at_the_new_file()
    {
        var client = await LoginAsync((await Data.EmployeeAsync()).Account);
        await client.PostAsync("api/Banner", Forms.Multipart(("bannerName", "Sale")).WithFile("imageFile"));
        var created = await WithDbAsync(db => db.Banners.SingleAsync());

        var response = await client.PutAsync($"api/Banner/{created.BannerId}",
            Forms.Multipart(("bannerName", "Big sale")).WithFile("imageFile"));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var updated = await WithDbAsync(db => db.Banners.SingleAsync());
        Assert.Equal("Big sale", updated.BannerName);
        Assert.NotEqual(created.ImageUrl, updated.ImageUrl);
        Assert.Equal($"http://test/Image/Banner/{updated.ImageUrl}",
            (await ReadJsonAsync(response)).GetProperty("imageUrl").GetString());
        Assert.False(File.Exists(Path.Combine(BannerFolder, created.ImageUrl!)));
        Assert.True(File.Exists(Path.Combine(BannerFolder, updated.ImageUrl!)));
    }

    [Fact]
    public async Task Deleted_banner_is_gone_from_the_list()
    {
        var client = await LoginAsync((await Data.EmployeeAsync()).Account);
        await client.PostAsync("api/Banner", Forms.Multipart(("bannerName", "Sale")).WithFile("imageFile"));
        var id = await WithDbAsync(db => db.Banners.Select(b => b.BannerId).SingleAsync());

        var response = await client.DeleteAsync($"api/Banner/{id}");

        Assert.Equal("Banner deleted successfully.", await response.Content.ReadAsStringAsync());
        Assert.Equal(0, (await ReadJsonAsync(await Client.GetAsync("api/Banner"))).GetArrayLength());
        await AssertProblemAsync(await Client.GetAsync($"api/Banner/{id}"), HttpStatusCode.NotFound, "Banner.NotFound");
    }
}
