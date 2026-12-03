using ElectronicStore.Domain.Constants;
using ElectronicStore.Domain.Entities;
using ElectronicStore.Domain.Enums;
using ElectronicStore.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Api.IntegrationTests.Infrastructure;

/// <summary>Seeds entities straight into the database for test arrangement.</summary>
public sealed class TestData(ApiFactory factory)
{
    public const string Password = "P@ssw0rd123";

    // Hashing once keeps the suite fast; BCrypt is deliberately slow.
    private static readonly string PasswordHash = BCrypt.Net.BCrypt.HashPassword(Password);

    private int _sequence;

    private int Next() => Interlocked.Increment(ref _sequence);

    public Task<Account> AccountAsync(string role, string? username = null, bool isActive = true) =>
        factory.WithDbAsync(async db =>
        {
            var account = await NewAccountAsync(db, role, username, isActive);
            await db.SaveChangesAsync();
            return account;
        });

    public Task<(Account Account, Customer Customer)> CustomerAsync(
        string? username = null, string? phone = null, int point = 0, bool isActive = true) =>
        factory.WithDbAsync(async db =>
        {
            var account = await NewAccountAsync(db, RoleNames.Customer, username, isActive);
            var customer = Customer.Register(account, $"Customer {account.Username}", phone ?? $"09{Next():00000000}");
            customer.UpdateContact(customer.FullName, customer.Phone, "1 Test Street");
            customer.Point = point;
            db.Customers.Add(customer);
            await db.SaveChangesAsync();
            return (account, customer);
        });

    /// <summary>A customer without an account, as created by guest checkout.</summary>
    public Task<Customer> GuestCustomerAsync(string phone) => factory.WithDbAsync(async db =>
    {
        var customer = Customer.CreateGuest("Guest", phone, null);
        db.Customers.Add(customer);
        await db.SaveChangesAsync();
        return customer;
    });

    public async Task<(Account Account, Employee Employee)> EmployeeAsync(string role = RoleNames.Employee)
    {
        return await factory.WithDbAsync(async db =>
        {
            var account = await NewAccountAsync(db, role, null, isActive: true);
            var job = new EmployeeJob(role, 10_000_000, new DateOnly(2024, 1, 1), null);
            var employee = Employee.Hire(
                account, $"Staff {account.Username}", new DateOnly(1995, 1, 1), $"08{Next():00000000}", job);
            db.Employees.Add(employee);
            await db.SaveChangesAsync();
            return (account, employee);
        });
    }

    public Task<(Account Account, Employee Employee)> AdminAsync() => EmployeeAsync(RoleNames.Admin);

    private async Task<Account> NewAccountAsync(AppDbContext db, string role, string? username, bool isActive)
    {
        username ??= $"{role.ToLowerInvariant()}{Next():000}";
        var roleId = await db.Roles.Where(r => r.RoleName == role).Select(r => r.RoleId).SingleAsync();
        var account = Account.Create(username, $"{username}@test.local", PasswordHash, roleId);
        account.SetActive(isActive);
        db.Accounts.Add(account);
        return account;
    }

    public Task<Category> CategoryAsync(string? name = null, bool isActive = true) => factory.WithDbAsync(async db =>
    {
        var category = Category.Create(name ?? $"Category {Next()}", isActive);
        category.ChangeImage("category.png");
        db.Categories.Add(category);
        await db.SaveChangesAsync();
        return category;
    });

    public Task<Brand> BrandAsync(string? name = null, bool isActive = true) => factory.WithDbAsync(async db =>
    {
        var brand = Brand.Create(name ?? $"Brand {Next()}", isActive);
        brand.ChangeImage("brand.png");
        db.Brands.Add(brand);
        await db.SaveChangesAsync();
        return brand;
    });

    public Task<Supplier> SupplierAsync(string? name = null) => factory.WithDbAsync(async db =>
    {
        var supplier = Supplier.Create(name ?? $"Supplier {Next()}", "0281234567", "HCMC");
        db.Suppliers.Add(supplier);
        await db.SaveChangesAsync();
        return supplier;
    });

    public async Task<Product> ProductAsync(
        string? name = null,
        decimal sellPrice = 1_000_000,
        decimal costPrice = 700_000,
        int stock = 10,
        bool isActive = true,
        int? categoryId = null,
        int? brandId = null,
        int? supplierId = null)
    {
        categoryId ??= (await CategoryAsync()).CategoryId;
        brandId ??= (await BrandAsync()).BrandId;
        var n = Next();
        return await factory.WithDbAsync(async db =>
        {
            var product = Product.Create(new ProductDetails(
                Name: name ?? $"Product {n}",
                Description: "{\"Công suất\":\"1000W\"}",
                Maintenance: 12,
                CostPrice: costPrice,
                OriginalPrice: sellPrice,
                SellPrice: sellPrice,
                StockQuantity: stock,
                CategoryId: categoryId.Value,
                BrandId: brandId.Value,
                SupplierId: supplierId,
                ManufactureYear: 2025,
                IsActive: isActive));
            product.ChangeMainImage($"product-{n}.jpg");
            db.Products.Add(product);
            await db.SaveChangesAsync();
            return product;
        });
    }

    public Task<ProductReview> ReviewAsync(
        int productId, int rating, bool isActive = true, string phone = "0900000000") =>
        factory.WithDbAsync(async db =>
        {
            var review = ProductReview.Submit(productId, "Khách hàng", phone, rating, "Sản phẩm tốt");
            if (isActive)
                review.Approve();
            db.ProductReviews.Add(review);
            await db.SaveChangesAsync();
            return review;
        });

    /// <summary>A staff reply to the review, which also approves it.</summary>
    public Task<ProductReview> ReplyAsync(int reviewId, string content = "Cảm ơn bạn") =>
        factory.WithDbAsync(async db =>
        {
            var review = await db.ProductReviews.SingleAsync(r => r.ReviewId == reviewId);
            var reply = review.Reply(content);
            db.ProductReviews.Add(reply);
            await db.SaveChangesAsync();
            return reply;
        });

    public Task<Voucher> VoucherAsync(
        string code,
        string discountType = "amount",
        decimal discountValue = 100_000,
        int quantity = 10,
        DateTime? start = null,
        DateTime? end = null,
        bool isActive = true) => factory.WithDbAsync(async db =>
    {
        var voucher = Voucher.Create(new VoucherDetails(
            code,
            $"Voucher {code}",
            Enum.Parse<DiscountType>(discountType, ignoreCase: true),
            discountValue,
            quantity,
            start ?? DateTime.Now.AddDays(-1),
            end ?? DateTime.Now.AddDays(1),
            isActive));
        db.Vouchers.Add(voucher);
        await db.SaveChangesAsync();
        return voucher;
    });

    /// <summary>A flash sale running all day today.</summary>
    public Task<FlashSaleItem> FlashSaleAsync(int productId, decimal salePrice, int quantity = 5) => factory.WithDbAsync(async db =>
    {
        var flashSale = FlashSale.Create(new FlashSaleSchedule(
            "Flash sale", null, DateOnly.FromDateTime(DateTime.Now), new TimeOnly(0, 0), new TimeOnly(23, 59, 59)));
        var item = flashSale.AddItem(productId, salePrice, quantity);
        db.FlashSales.Add(flashSale);
        await db.SaveChangesAsync();
        return item;
    });

    public Task CartItemAsync(int accountId, int productId, int quantity) => factory.WithDbAsync(async db =>
    {
        db.Carts.Add(Cart.Create(accountId, productId, quantity));
        await db.SaveChangesAsync();
    });

    public Task<Order> OrderAsync(
        int customerId,
        Product product,
        int quantity = 1,
        string status = "Pending",
        string paymentMethod = "COD",
        DateTime? orderDate = null) => factory.WithDbAsync(async db =>
    {
        var order = new Order
        {
            OrderCode = $"OD{Next():000000}",
            CustomerId = customerId,
            FullName = "Order Owner",
            PhoneNumber = "0900000000",
            ShippingAddress = "1 Test Street",
            OrderDate = orderDate ?? DateTime.Now,
            TotalAmount = product.SellPrice * quantity,
            Status = Enum.Parse<OrderStatus>(status),
            PaymentMethod = Enum.Parse<PaymentMethod>(paymentMethod)
        };
        order.OrderDetails.Add(new OrderDetail
        {
            ProductId = product.ProductId,
            Quantity = quantity,
            UnitPrice = product.SellPrice,
            TotalPrice = product.SellPrice * quantity
        });
        db.Orders.Add(order);
        await db.SaveChangesAsync();
        return order;
    });

    /// <summary>An import of one unit of a new product that costs <paramref name="totalAmount"/>.</summary>
    public async Task<Import> ImportAsync(
        int supplierId,
        int employeeId,
        decimal totalAmount,
        string status = "Delivered",
        DateTime? importDate = null)
    {
        var product = await ProductAsync(costPrice: totalAmount);
        return await factory.WithDbAsync(async db =>
        {
            var import = Import.Create($"IM{Next():000000}", supplierId, employeeId, importDate ?? DateTime.Now, note: null);
            import.AddLine(product.ProductId, quantity: 1, totalAmount);
            switch (Enum.Parse<ImportStatus>(status))
            {
                case ImportStatus.Delivered: import.Deliver(); break;
                case ImportStatus.Cancelled: import.Cancel(); break;
            }

            db.Imports.Add(import);
            await db.SaveChangesAsync();
            return import;
        });
    }

    public Task<Payment> PaymentAsync(Order order, string status = "UnPaid", string? method = null) => factory.WithDbAsync(async db =>
    {
        var payment = new Payment
        {
            OrderCode = order.OrderCode,
            CustomerId = order.CustomerId,
            Amount = order.TotalAmount,
            Status = Enum.Parse<PaymentStatus>(status),
            Method = method is null ? order.PaymentMethod : Enum.Parse<PaymentMethod>(method)
        };
        db.Payments.Add(payment);
        await db.SaveChangesAsync();
        return payment;
    });
}
