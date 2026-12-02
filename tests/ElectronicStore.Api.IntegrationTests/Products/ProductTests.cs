using System.Net;
using System.Text.Json;
using ElectronicStore.Api.IntegrationTests.Infrastructure;

namespace ElectronicStore.Api.IntegrationTests.Products;

public class ProductTests(ApiFactory factory) : IntegrationTest(factory)
{
    private static List<int> Ids(JsonElement page) =>
        page.GetProperty("data").EnumerateArray().Select(p => p.GetProperty("productId").GetInt32()).ToList();

    [Fact]
    public async Task GetAll_pages_twelve_by_default_newest_first()
    {
        var supplier = await Data.SupplierAsync();
        var ids = new List<int>();
        for (var i = 0; i < 15; i++)
            ids.Add((await Data.ProductAsync(supplierId: supplier.SupplierId)).ProductId);

        var first = await ReadJsonAsync(await Client.GetAsync("api/Products/GetAll"));
        var second = await ReadJsonAsync(await Client.GetAsync("api/Products/GetAll?pageNumber=2"));

        Assert.Equal(15, first.GetProperty("totalItems").GetInt32());
        Assert.Equal(2, first.GetProperty("totalPages").GetInt32());
        Assert.Equal(12, Ids(first).Count);
        Assert.Equal(3, Ids(second).Count);
        Assert.Equal(ids.AsEnumerable().Reverse().Take(12), Ids(first));
    }

    [Fact]
    public async Task GetAll_filters_by_category_and_brand_and_includes_inactive_products()
    {
        var supplier = await Data.SupplierAsync();
        var tv = await Data.CategoryAsync("TV");
        var sony = await Data.BrandAsync("Sony");
        var match = await Data.ProductAsync(categoryId: tv.CategoryId, brandId: sony.BrandId, supplierId: supplier.SupplierId);
        var hidden = await Data.ProductAsync(categoryId: tv.CategoryId, brandId: sony.BrandId, supplierId: supplier.SupplierId, isActive: false);
        await Data.ProductAsync(categoryId: tv.CategoryId, supplierId: supplier.SupplierId);
        await Data.ProductAsync(brandId: sony.BrandId, supplierId: supplier.SupplierId);

        var page = await ReadJsonAsync(await Client.GetAsync($"api/Products/GetAll?categoryId={tv.CategoryId}&BrandId={sony.BrandId}"));

        Assert.Equal(new[] { hidden.ProductId, match.ProductId }.Order(), Ids(page).Order());
    }

    [Fact]
    public async Task GetAll_sorts_by_original_price()
    {
        var supplier = await Data.SupplierAsync();
        var mid = await Data.ProductAsync(sellPrice: 2_000_000, supplierId: supplier.SupplierId);
        var cheap = await Data.ProductAsync(sellPrice: 1_000_000, supplierId: supplier.SupplierId);
        var pricey = await Data.ProductAsync(sellPrice: 3_000_000, supplierId: supplier.SupplierId);

        var page = await ReadJsonAsync(await Client.GetAsync("api/Products/GetAll?sortBy=price&sortOrder=asc"));

        Assert.Equal([cheap.ProductId, mid.ProductId, pricey.ProductId], Ids(page));
    }

    [Fact]
    public async Task GetAll_lists_a_product_without_supplier()
    {
        var product = await Data.ProductAsync(supplierId: null);

        var page = await ReadJsonAsync(await Client.GetAsync("api/Products/GetAll"));

        Assert.Equal([product.ProductId], Ids(page));
        Assert.Equal(JsonValueKind.Null, page.GetProperty("data")[0].GetProperty("supplierId").ValueKind);
    }

    [Fact]
    public async Task Search_needs_a_term_and_pages_stay_within_limits()
    {
        var noTerm = await Client.GetAsync("api/Products/Search");
        var hugePage = await Client.GetAsync("api/Products/GetAll?pageSize=1000");
        var pageZero = await Client.GetAsync("api/Products/GetAll?pageNumber=0");

        await AssertValidationErrorAsync(noTerm, "Search");
        await AssertValidationErrorAsync(hugePage, "PageSize");
        await AssertValidationErrorAsync(pageZero, "Page");
    }

    [Fact]
    public async Task Supplier_filter_is_for_staff_only()
    {
        var supplier = await Data.SupplierAsync();
        var product = await Data.ProductAsync(supplierId: supplier.SupplierId);
        await Data.ProductAsync(supplierId: (await Data.SupplierAsync()).SupplierId);
        var staff = await LoginAsync((await Data.EmployeeAsync()).Account);

        var anonymous = await Client.GetAsync($"api/Products/FilterBySupllierID{supplier.SupplierId}");
        var page = await ReadJsonAsync(await staff.GetAsync($"api/Products/FilterBySupllierID{supplier.SupplierId}"));

        Assert.Equal(HttpStatusCode.Unauthorized, anonymous.StatusCode);
        Assert.Equal([product.ProductId], Ids(page));
    }

    [Fact]
    public async Task Search_matches_part_of_the_name()
    {
        var supplier = await Data.SupplierAsync();
        var fridge = await Data.ProductAsync(name: "Tủ lạnh Samsung Inverter", supplierId: supplier.SupplierId);
        await Data.ProductAsync(name: "Máy giặt LG", supplierId: supplier.SupplierId);

        var page = await ReadJsonAsync(await Client.GetAsync("api/Products/Search?search=Samsung"));

        Assert.Equal([fridge.ProductId], Ids(page));
    }

    [Fact]
    public async Task List_and_detail_show_flash_sale_price()
    {
        var supplier = await Data.SupplierAsync();
        var product = await Data.ProductAsync(sellPrice: 1_000_000, supplierId: supplier.SupplierId);
        await Data.FlashSaleAsync(product.ProductId, salePrice: 750_000);

        var list = await ReadJsonAsync(await Client.GetAsync("api/Products/GetAll"));
        var detail = await ReadJsonAsync(await Client.GetAsync($"api/Products/{product.ProductId}"));

        Assert.Equal(750_000, list.GetProperty("data")[0].GetProperty("sellPrice").GetDecimal());
        Assert.Equal(750_000, detail.GetProperty("sellPrice").GetDecimal());
        Assert.Equal(1_000_000, detail.GetProperty("originalPrice").GetDecimal());
    }

    [Fact]
    public async Task Detail_parses_description_and_counts_sales()
    {
        var (_, customer) = await Data.CustomerAsync();
        var product = await Data.ProductAsync();
        await Data.OrderAsync(customer.CustomerId, product, quantity: 2);
        await Data.OrderAsync(customer.CustomerId, product, quantity: 3);

        var detail = await ReadJsonAsync(await Client.GetAsync($"api/Products/{product.ProductId}"));

        Assert.Equal(5, detail.GetProperty("soldQuantity").GetInt32());
        Assert.Equal("1000W", detail.GetProperty("description").GetProperty("Công suất").GetString());
        Assert.StartsWith("http://test/Image/Product/product-", detail.GetProperty("mainImage").GetString());
        Assert.Empty(detail.GetProperty("subImages").EnumerateArray());
    }

    [Fact]
    public async Task Cost_price_is_shown_to_staff_only()
    {
        var product = await Data.ProductAsync(costPrice: 650_000);
        var staff = await LoginAsync((await Data.EmployeeAsync()).Account);
        var (customerAccount, _) = await Data.CustomerAsync();
        var customer = await LoginAsync(customerAccount);

        var anonymous = await ReadJsonAsync(await Client.GetAsync($"api/Products/{product.ProductId}"));
        var asCustomer = await ReadJsonAsync(await customer.GetAsync("api/Products/GetAll"));
        var asStaff = await ReadJsonAsync(await staff.GetAsync($"api/Products/{product.ProductId}"));

        Assert.False(anonymous.TryGetProperty("costPrice", out _));
        Assert.False(asCustomer.GetProperty("data")[0].TryGetProperty("costPrice", out _));
        Assert.Equal(650_000, asStaff.GetProperty("costPrice").GetDecimal());
    }

    [Fact]
    public async Task Reviews_come_with_their_reply_and_replies_do_not_count_twice_in_the_rating()
    {
        var product = await Data.ProductAsync();
        var five = await Data.ReviewAsync(product.ProductId, rating: 5);
        await Data.ReviewAsync(product.ProductId, rating: 5, parentId: five.ReviewId, fullName: "Staff");
        await Data.ReviewAsync(product.ProductId, rating: 2);
        await Data.ReviewAsync(product.ProductId, rating: 1, isActive: false);

        var detail = await ReadJsonAsync(await Client.GetAsync($"api/Products/{product.ProductId}"));

        Assert.Equal(3.5, detail.GetProperty("averageRating").GetDouble());
        Assert.Equal(3, detail.GetProperty("amountReview").GetInt32());
        var reviews = detail.GetProperty("productReview").EnumerateArray().ToList();
        Assert.Equal(2, reviews.Count);
        var replied = reviews.Single(r => r.GetProperty("reviewId").GetInt32() == five.ReviewId);
        Assert.Equal("Staff", replied.GetProperty("replyReview").GetProperty("name").GetString());
        Assert.Equal(five.ReviewId, replied.GetProperty("replyReview").GetProperty("parentID").GetInt32());
    }

    [Fact]
    public async Task Product_without_reviews_has_null_review_list()
    {
        var product = await Data.ProductAsync();

        var detail = await ReadJsonAsync(await Client.GetAsync($"api/Products/{product.ProductId}"));

        Assert.Equal(JsonValueKind.Null, detail.GetProperty("productReview").ValueKind);
        Assert.Equal(0, detail.GetProperty("averageRating").GetDouble());
    }

    [Fact]
    public async Task Stock_quantity_is_public()
    {
        var product = await Data.ProductAsync(stock: 7);

        var stock = await ReadJsonAsync(await Client.GetAsync($"api/Products/getStockQuantity/{product.ProductId}"));
        var unknown = await Client.GetAsync("api/Products/getStockQuantity/999");

        Assert.Equal(7, stock.GetProperty("stockQuantity").GetInt32());
        await AssertProblemAsync(unknown, HttpStatusCode.NotFound, "Product.NotFound");
    }

    [Fact]
    public async Task Detail_of_unknown_product_returns_404()
    {
        var response = await Client.GetAsync("api/Products/999");

        await AssertProblemAsync(response, HttpStatusCode.NotFound, "Product.NotFound");
    }
}
