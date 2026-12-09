using ElectronicStore.Api.IntegrationTests.Infrastructure;
using ElectronicStore.Domain.Entities;
using ElectronicStore.Domain.Enums;
using ElectronicStore.Infrastructure.Outbox;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Api.IntegrationTests.Maintenance;

/// <summary>The clean-up job removes what is only kept for a while and leaves everything recent alone.</summary>
public class MaintenanceTests(ApiFactory factory) : IntegrationTest(factory)
{
    private static readonly DateTime LongAgo = DateTime.UtcNow.AddYears(-2);

    private string ImageFile(string folder, string fileName)
    {
        var path = Path.Combine(Factory.WebRoot, "Image", folder, fileName);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllBytes(path, [1]);
        return path;
    }

    private Task DeleteBrandAsync(int brandId, DateTime deletedAt) => WithDbAsync(async db =>
    {
        var brand = await db.Brands.SingleAsync(b => b.BrandId == brandId);
        brand.MarkDeleted(deletedAt, null);
        await db.SaveChangesAsync();
    });

    [Fact]
    public async Task A_brand_deleted_long_ago_loses_its_image_but_a_recent_one_keeps_it()
    {
        var old = await Data.BrandAsync("Old");
        var recent = await Data.BrandAsync("Recent");
        var oldFile = ImageFile("Brand", old.BrandImage!);
        await DeleteBrandAsync(old.BrandId, LongAgo);
        await DeleteBrandAsync(recent.BrandId, DateTime.UtcNow);

        await Factory.RunMaintenanceAsync();

        var brands = await WithDbAsync(db => db.Brands.IgnoreQueryFilters().ToDictionaryAsync(b => b.BrandId));
        Assert.Null(brands[old.BrandId].BrandImage);
        Assert.True(brands[old.BrandId].IsDeleted);
        Assert.Equal(recent.BrandImage, brands[recent.BrandId].BrandImage);
        Assert.False(File.Exists(oldFile));
    }

    [Fact]
    public async Task A_product_deleted_long_ago_loses_every_image()
    {
        var product = await Data.ProductAsync();
        var images = await WithDbAsync(db => db.ProductImages.Where(i => i.ProductId == product.ProductId)
            .Select(i => i.UrlProductImage).ToListAsync());
        var files = images.Select(image => ImageFile("Product", image)).ToList();
        await WithDbAsync(async db =>
        {
            var stored = await db.Products.SingleAsync(p => p.ProductId == product.ProductId);
            stored.MarkDeleted(LongAgo, null);
            await db.SaveChangesAsync();
        });

        await Factory.RunMaintenanceAsync();

        Assert.False(await WithDbAsync(db => db.ProductImages.IgnoreQueryFilters().AnyAsync()));
        Assert.True(await WithDbAsync(db => db.Products.IgnoreQueryFilters().AnyAsync(p => p.ProductId == product.ProductId)));
        Assert.All(files, file => Assert.False(File.Exists(file)));
    }

    [Fact]
    public async Task Old_audit_logs_and_handled_outbox_messages_are_removed()
    {
        await WithDbAsync(async db =>
        {
            db.AuditLogs.AddRange(
                new AuditLog { Action = AuditAction.Update, EntityName = "Brand", EntityId = "1", TimestampUtc = LongAgo },
                new AuditLog { Action = AuditAction.Update, EntityName = "Brand", EntityId = "2", TimestampUtc = DateTime.UtcNow });

            var handledLongAgo = OutboxMessage.Create("Old", "{}", LongAgo);
            handledLongAgo.MarkProcessed(LongAgo);
            var handledToday = OutboxMessage.Create("Today", "{}", DateTime.UtcNow);
            handledToday.MarkProcessed(DateTime.UtcNow);
            var waiting = OutboxMessage.Create("Waiting", "{}", LongAgo);
            db.OutboxMessages.AddRange(handledLongAgo, handledToday, waiting);

            await db.SaveChangesAsync();
        });

        await Factory.RunMaintenanceAsync();

        Assert.Equal(["2"], await WithDbAsync(db => db.AuditLogs.Select(l => l.EntityId).ToListAsync()));
        Assert.Equal(["Today", "Waiting"],
            await WithDbAsync(db => db.OutboxMessages.OrderBy(m => m.Type).Select(m => m.Type).ToListAsync()));
    }
}
