using System.Net;
using System.Net.Http.Json;
using ElectronicStore.Api.IntegrationTests.Infrastructure;
using ElectronicStore.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Api.IntegrationTests.Imports;

public class ImportTests(ApiFactory factory) : IntegrationTest(factory)
{
    private static FormUrlEncodedContent StatusForm(int importId, string status) => new(new Dictionary<string, string>
    {
        ["importId"] = importId.ToString(),
        ["status"] = status
    });

    private Task<int> StockOfAsync(int productId) =>
        WithDbAsync(async db => (await db.Products.FindAsync(productId))!.StockQuantity);

    [Fact]
    public async Task Create_records_pending_unpaid_import_priced_at_cost_without_touching_stock()
    {
        var (staffAccount, staff) = await Data.EmployeeAsync();
        var supplier = await Data.SupplierAsync();
        var tv = await Data.ProductAsync(costPrice: 6_000_000, stock: 2, supplierId: supplier.SupplierId);
        var fan = await Data.ProductAsync(costPrice: 300_000, stock: 0, supplierId: supplier.SupplierId);
        var client = await LoginAsync(staffAccount);

        var response = await client.PostAsJsonAsync("api/Import/create", new
        {
            supplierID = supplier.SupplierId,
            note = "Monthly restock",
            importDetails = new[]
            {
                new { productID = tv.ProductId, quantity = 3 },
                new { productID = fan.ProductId, quantity = 10 }
            }
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        await WithDbAsync(async db =>
        {
            var import = await db.Imports.Include(i => i.ImportDetails).SingleAsync();
            Assert.Equal(DateTime.Now.ToString("ddMMyyyy") + "1001", import.ImportCode);
            Assert.Equal(ImportStatus.Pending, import.Status);
            Assert.Equal(PaymentStatus.UnPaid, import.PaymentStatus);
            Assert.Equal(staff.EmployeeId, import.EmployeeId);
            Assert.Equal(21_000_000, import.TotalAmount);
            Assert.Equal(2, import.ImportDetails.Count);
        });
        Assert.Equal(2, await StockOfAsync(tv.ProductId));
    }

    [Fact]
    public async Task Create_rejects_product_from_another_supplier()
    {
        var (staffAccount, _) = await Data.EmployeeAsync();
        var supplier = await Data.SupplierAsync();
        var otherSupplier = await Data.SupplierAsync();
        var product = await Data.ProductAsync(supplierId: otherSupplier.SupplierId);
        var client = await LoginAsync(staffAccount);

        var response = await client.PostAsJsonAsync("api/Import/create", new
        {
            supplierID = supplier.SupplierId,
            note = "x",
            importDetails = new[] { new { productID = product.ProductId, quantity = 1 } }
        });

        await AssertProblemAsync(response, HttpStatusCode.BadRequest, "Import.ProductFromAnotherSupplier");
        Assert.Equal(0, await WithDbAsync(db => db.Imports.CountAsync()));
    }

    [Fact]
    public async Task Delivering_import_adds_stock_then_it_can_be_paid()
    {
        var (staffAccount, _) = await Data.EmployeeAsync();
        var supplier = await Data.SupplierAsync();
        var product = await Data.ProductAsync(costPrice: 100_000, stock: 1, supplierId: supplier.SupplierId);
        var client = await LoginAsync(staffAccount);
        await client.PostAsJsonAsync("api/Import/create", new
        {
            supplierID = supplier.SupplierId,
            note = "x",
            importDetails = new[] { new { productID = product.ProductId, quantity = 4 } }
        });
        var importId = await WithDbAsync(db => db.Imports.Select(i => i.ImportId).SingleAsync());

        var delivered = await client.PutAsync("api/Import/update-status", StatusForm(importId, "Delivered"));
        var paid = await client.PutAsync($"api/Import/update-payment?importId={importId}", null);

        Assert.Equal(HttpStatusCode.OK, delivered.StatusCode);
        Assert.Equal(HttpStatusCode.OK, paid.StatusCode);
        Assert.Equal(5, await StockOfAsync(product.ProductId));
        Assert.Equal(PaymentStatus.Paid, await WithDbAsync(db => db.Imports.Select(i => i.PaymentStatus).SingleAsync()));
    }

    [Fact]
    public async Task Cancelling_import_leaves_stock_and_finished_import_cannot_change()
    {
        var (staffAccount, staff) = await Data.EmployeeAsync();
        var supplier = await Data.SupplierAsync();
        var pending = await Data.ImportAsync(supplier.SupplierId, staff.EmployeeId, 1_000_000, status: "Pending");
        var delivered = await Data.ImportAsync(supplier.SupplierId, staff.EmployeeId, 1_000_000, status: "Delivered");
        var client = await LoginAsync(staffAccount);

        var cancelled = await client.PutAsync("api/Import/update-status", StatusForm(pending.ImportId, "Cancelled"));
        var invalid = await client.PutAsync("api/Import/update-status", StatusForm(delivered.ImportId, "Cancelled"));

        Assert.Equal(HttpStatusCode.OK, cancelled.StatusCode);
        await AssertProblemAsync(invalid, HttpStatusCode.Conflict, "Import.NotPending");
    }

    [Fact]
    public async Task Pending_import_cannot_be_paid()
    {
        var (staffAccount, staff) = await Data.EmployeeAsync();
        var supplier = await Data.SupplierAsync();
        var pending = await Data.ImportAsync(supplier.SupplierId, staff.EmployeeId, 1_000_000, status: "Pending");
        var client = await LoginAsync(staffAccount);

        var response = await client.PutAsync($"api/Import/update-payment?importId={pending.ImportId}", null);

        await AssertProblemAsync(response, HttpStatusCode.Conflict, "Import.NotPayable");
    }

    [Fact]
    public async Task Create_rejects_an_empty_or_repeated_product_list()
    {
        var (staffAccount, _) = await Data.EmployeeAsync();
        var supplier = await Data.SupplierAsync();
        var product = await Data.ProductAsync(supplierId: supplier.SupplierId);
        var client = await LoginAsync(staffAccount);
        var line = new { productID = product.ProductId, quantity = 1 };

        var empty = await client.PostAsJsonAsync("api/Import/create",
            new { supplierID = supplier.SupplierId, importDetails = Array.Empty<object>() });
        var repeated = await client.PostAsJsonAsync("api/Import/create",
            new { supplierID = supplier.SupplierId, importDetails = new[] { line, line } });

        await AssertValidationErrorAsync(empty, "ImportDetails");
        await AssertValidationErrorAsync(repeated, "ImportDetails");
        Assert.Equal(0, await WithDbAsync(db => db.Imports.CountAsync()));
    }

    [Fact]
    public async Task Unknown_import_code_returns_404()
    {
        var (staffAccount, _) = await Data.EmployeeAsync();
        var client = await LoginAsync(staffAccount);

        await AssertProblemAsync(await client.GetAsync("api/Import/NOPE"), HttpStatusCode.NotFound, "Import.NotFound");
    }

    [Fact]
    public async Task Second_import_of_the_day_gets_the_next_code()
    {
        var (staffAccount, _) = await Data.EmployeeAsync();
        var supplier = await Data.SupplierAsync();
        var product = await Data.ProductAsync(supplierId: supplier.SupplierId);
        var client = await LoginAsync(staffAccount);
        var body = new { supplierID = supplier.SupplierId, importDetails = new[] { new { productID = product.ProductId, quantity = 1 } } };

        await client.PostAsJsonAsync("api/Import/create", body);
        await client.PostAsJsonAsync("api/Import/create", body);

        var codes = await WithDbAsync(db => db.Imports.OrderBy(i => i.ImportCode).Select(i => i.ImportCode).ToListAsync());
        var today = DateTime.Now.ToString("ddMMyyyy");
        Assert.Equal([today + "1001", today + "1002"], codes);
    }
}
