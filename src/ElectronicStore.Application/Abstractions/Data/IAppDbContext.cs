using ElectronicStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Abstractions.Data;

/// <summary>
/// Unit of work for use cases. EF Core's DbContext already is one, so no repository layer on top.
/// </summary>
public interface IAppDbContext
{
    DbSet<Account> Accounts { get; }
    DbSet<AccountLoginProvider> AccountLoginProviders { get; }
    DbSet<AccountToken> AccountTokens { get; }
    DbSet<AuditLog> AuditLogs { get; }
    DbSet<Banner> Banners { get; }
    DbSet<Brand> Brands { get; }
    DbSet<Cart> Carts { get; }
    DbSet<Category> Categories { get; }
    DbSet<Customer> Customers { get; }
    DbSet<Employee> Employees { get; }
    DbSet<FavoriteProduct> FavoriteProducts { get; }
    DbSet<FlashSale> FlashSales { get; }
    DbSet<FlashSaleItem> FlashSaleItems { get; }
    DbSet<Import> Imports { get; }
    DbSet<ImportDetail> ImportDetails { get; }
    DbSet<Order> Orders { get; }
    DbSet<OrderDetail> OrderDetails { get; }
    DbSet<Payment> Payments { get; }
    DbSet<Product> Products { get; }
    DbSet<ProductImage> ProductImages { get; }
    DbSet<ProductReview> ProductReviews { get; }
    DbSet<QuestionAndAnswer> QuestionAndAnswers { get; }
    DbSet<Role> Roles { get; }
    DbSet<Supplier> Suppliers { get; }
    DbSet<Voucher> Vouchers { get; }

    DbSet<TEntity> Set<TEntity>() where TEntity : class;

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
