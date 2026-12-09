using System.Net;
using ElectronicStore.Api.IntegrationTests.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Api.IntegrationTests.Catalog;

public class SupplierTests(ApiFactory factory) : IntegrationTest(factory)
{
    [Fact]
    public async Task Staff_can_create_update_and_delete_a_supplier()
    {
        var client = await LoginAsync((await Data.EmployeeAsync()).Account);

        var created = await client.PostAsync("api/Supplier", Form("Acme", "0281234567"));
        var id = await WithDbAsync(db => db.Suppliers.Select(s => s.SupplierId).SingleAsync());
        var updated = await client.PutAsync($"api/Supplier/{id}", Form("Acme Group", "0287654321"));
        var supplier = await ReadJsonAsync(await Client.GetAsync($"api/Supplier/{id}"));
        var deleted = await client.DeleteAsync($"api/Supplier/{id}");

        Assert.Equal("Supplier created successfully.", await ReadMessageAsync(created));
        Assert.Equal("Supplier updated successfully.", await ReadMessageAsync(updated));
        Assert.Equal("Supplier deleted successfully.", await ReadMessageAsync(deleted));
        Assert.Equal("Acme Group", supplier.GetProperty("supplierName").GetString());
        Assert.Equal("0287654321", supplier.GetProperty("supplierPhone").GetString());
        Assert.Equal("HCMC", supplier.GetProperty("supplierAddress").GetString());
        Assert.False(await WithDbAsync(db => db.Suppliers.AnyAsync()));
    }

    [Fact]
    public async Task Listing_shows_only_the_supplier_fields()
    {
        await Data.SupplierAsync("Acme");

        var supplier = (await ReadJsonAsync(await Client.GetAsync("api/Supplier/GetAll"))).EnumerateArray().Single();

        Assert.Equal(
            ["supplierId", "supplierName", "supplierPhone", "supplierAddress"],
            supplier.EnumerateObject().Select(p => p.Name));
    }

    [Theory]
    [InlineData("", "0281234567", "SupplierName")]
    [InlineData("Acme", "02812345678", "SupplierPhone")]
    [InlineData("Acme", "hotline", "SupplierPhone")]
    public async Task Invalid_supplier_is_rejected(string name, string phone, string field)
    {
        var client = await LoginAsync((await Data.EmployeeAsync()).Account);

        var response = await client.PostAsync("api/Supplier", Form(name, phone));

        await AssertValidationErrorAsync(response, field);
        Assert.False(await WithDbAsync(db => db.Suppliers.AnyAsync()));
    }

    [Fact]
    public async Task Anonymous_callers_cannot_change_suppliers()
    {
        var supplier = await Data.SupplierAsync();

        var create = await Client.PostAsync("api/Supplier", Form("Acme", "0281234567"));
        var update = await Client.PutAsync($"api/Supplier/{supplier.SupplierId}", Form("Acme", "0281234567"));
        var delete = await Client.DeleteAsync($"api/Supplier/{supplier.SupplierId}");

        Assert.All([create, update, delete], r => Assert.Equal(HttpStatusCode.Unauthorized, r.StatusCode));
        Assert.Equal(1, await WithDbAsync(db => db.Suppliers.CountAsync()));
    }

    [Fact]
    public async Task Unknown_supplier_is_a_not_found_problem()
    {
        var response = await Client.GetAsync("api/Supplier/999");

        await AssertErrorAsync(response, HttpStatusCode.NotFound, "Supplier.NotFound");
    }

    private static FormUrlEncodedContent Form(string name, string phone) => new(new Dictionary<string, string>
    {
        ["supplierName"] = name,
        ["supplierPhone"] = phone,
        ["supplierAddress"] = "HCMC"
    });
}
