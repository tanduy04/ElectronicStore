using ElectronicStore.Domain.Entities;

namespace ElectronicStore.Domain.UnitTests.Entities;

public class ProductTests
{
    private static ProductDetails Details(
        string name = "Tivi Sony",
        decimal originalPrice = 16_000_000,
        decimal sellPrice = 15_000_000,
        int stock = 5) =>
        new(name, "{\"Kích thước\":\"55 inch\"}", 24, 12_000_000, originalPrice, sellPrice, stock, 1, 2, 3, 2026, true);

    [Fact]
    public void Missing_list_price_falls_back_to_the_selling_price()
    {
        var product = Product.Create(Details(originalPrice: 0));

        Assert.Equal(15_000_000, product.OriginalPrice);
        Assert.Equal(15_000_000, product.SellPrice);
    }

    [Fact]
    public void Update_trims_the_name_and_keeps_the_list_price()
    {
        var product = Product.Create(Details());

        product.Update(Details(name: "  Tivi Sony 2026 ", originalPrice: 17_000_000));

        Assert.Equal("Tivi Sony 2026", product.ProductName);
        Assert.Equal(17_000_000, product.OriginalPrice);
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(0, -1)]
    public void Negative_price_or_stock_is_rejected(int sellPrice, int stock) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Product.Create(Details(sellPrice: sellPrice, stock: stock)));

    [Fact]
    public void Changing_the_main_image_returns_the_replaced_file()
    {
        var product = Product.Create(Details());

        var first = product.ChangeMainImage("a.png");
        var second = product.ChangeMainImage("b.png");

        Assert.Null(first);
        Assert.Equal("a.png", second);
        Assert.Equal("b.png", Assert.Single(product.ProductImages).UrlProductImage);
    }

    [Fact]
    public void Replacing_sub_images_keeps_the_main_image()
    {
        var product = Product.Create(Details());
        product.ChangeMainImage("main.png");
        product.ReplaceSubImages(["a.png", "b.png"]);

        var replaced = product.ReplaceSubImages(["c.png"]);

        Assert.Equal(["a.png", "b.png"], replaced);
        Assert.Equal(["main.png", "c.png"], product.ProductImages.Select(i => i.UrlProductImage));
        Assert.True(product.ProductImages.Single(i => i.UrlProductImage == "main.png").ImageMain);
    }
}
