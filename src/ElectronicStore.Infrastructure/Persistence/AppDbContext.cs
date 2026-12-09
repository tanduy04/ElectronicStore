using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Domain.Entities;
using ElectronicStore.Infrastructure.Outbox;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IAppDbContext
{
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<AccountLoginProvider> AccountLoginProviders => Set<AccountLoginProvider>();
    public DbSet<AccountToken> AccountTokens => Set<AccountToken>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<Banner> Banners => Set<Banner>();
    public DbSet<Brand> Brands => Set<Brand>();
    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<FavoriteProduct> FavoriteProducts => Set<FavoriteProduct>();
    public DbSet<FlashSale> FlashSales => Set<FlashSale>();
    public DbSet<FlashSaleItem> FlashSaleItems => Set<FlashSaleItem>();
    public DbSet<Import> Imports => Set<Import>();
    public DbSet<ImportDetail> ImportDetails => Set<ImportDetail>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductImage> ProductImages => Set<ProductImage>();
    public DbSet<ProductReview> ProductReviews => Set<ProductReview>();
    public DbSet<QuestionAndAnswer> QuestionAndAnswers => Set<QuestionAndAnswer>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Voucher> Vouchers => Set<Voucher>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) => modelBuilder
        .ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly)
        .IgnoreDomainEvents()
        .ApplySoftDeleteQueryFilters()
        .ApplyAuditableDefaults();
}
