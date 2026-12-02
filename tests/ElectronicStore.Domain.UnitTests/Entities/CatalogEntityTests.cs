using ElectronicStore.Domain.Entities;

namespace ElectronicStore.Domain.UnitTests.Entities;

public class CatalogEntityTests
{
    [Fact]
    public void Brand_is_created_with_a_trimmed_name()
    {
        var brand = Brand.Create("  Sony  ", isActive: false);

        Assert.Equal("Sony", brand.BrandName);
        Assert.False(brand.IsActive);
        Assert.Null(brand.BrandImage);
    }

    [Fact]
    public void Brand_update_replaces_name_and_status()
    {
        var brand = Brand.Create("Sony", isActive: true);

        brand.Update("LG", isActive: false);
        brand.ChangeImage("lg.png");

        Assert.Equal("LG", brand.BrandName);
        Assert.False(brand.IsActive);
        Assert.Equal("lg.png", brand.BrandImage);
    }

    [Fact]
    public void Category_is_created_with_a_trimmed_name()
    {
        var category = Category.Create(" Tivi ", isActive: true);

        category.ChangeImage("tv.png");

        Assert.Equal("Tivi", category.CategoryName);
        Assert.True(category.IsActive);
        Assert.Equal("tv.png", category.CategoryImage);
    }

    [Fact]
    public void Banner_can_be_renamed()
    {
        var banner = Banner.Create("Summer sale");

        banner.Rename(" Winter sale ");

        Assert.Equal("Winter sale", banner.BannerName);
    }

    [Fact]
    public void Supplier_fields_are_trimmed()
    {
        var supplier = Supplier.Create(" Acme ", " 0281234567 ", " HCMC ");

        Assert.Equal("Acme", supplier.SupplierName);
        Assert.Equal("0281234567", supplier.SupplierPhone);
        Assert.Equal("HCMC", supplier.SupplierAddress);
    }

    public static TheoryData<Action> BlankValues => new()
    {
        () => Brand.Create(" ", isActive: true),
        () => Brand.Create("Sony", isActive: true).ChangeImage(""),
        () => Category.Create("", isActive: true),
        () => Category.Create("Tivi", isActive: true).ChangeImage(" "),
        () => Banner.Create(" "),
        () => Banner.Create("Sale").ChangeImage(""),
        () => Supplier.Create("Acme", " ", "HCMC"),
        () => Supplier.Create("Acme", "0281234567", null!)
    };

    [Theory]
    [MemberData(nameof(BlankValues))]
    public void Blank_values_are_rejected(Action action) => Assert.ThrowsAny<ArgumentException>(action);
}
