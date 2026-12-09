using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Storage;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Maintenance.Commands.PurgeDeletedImages;

internal sealed class PurgeDeletedImagesCommandHandler(IAppDbContext db, IImageStorage storage)
    : IRequestHandler<PurgeDeletedImagesCommand, int>
{
    public async Task<int> Handle(PurgeDeletedImagesCommand request, CancellationToken cancellationToken)
    {
        var cutoff = request.DeletedBeforeUtc;
        var files = new List<(ImageFolder Folder, string FileName)>();

        var brands = await db.Brands.IgnoreQueryFilters()
            .Where(b => b.IsDeleted && b.DeletedAt < cutoff && b.BrandImage != null)
            .ToListAsync(cancellationToken);
        files.AddRange(brands.Select(b => (ImageFolder.Brands, b.RemoveImage()!)));

        var categories = await db.Categories.IgnoreQueryFilters()
            .Where(c => c.IsDeleted && c.DeletedAt < cutoff && c.CategoryImage != null)
            .ToListAsync(cancellationToken);
        files.AddRange(categories.Select(c => (ImageFolder.Categories, c.RemoveImage()!)));

        var banners = await db.Banners.IgnoreQueryFilters()
            .Where(b => b.IsDeleted && b.DeletedAt < cutoff && b.ImageUrl != null)
            .ToListAsync(cancellationToken);
        files.AddRange(banners.Select(b => (ImageFolder.Banners, b.RemoveImage()!)));

        var products = await db.Products.IgnoreQueryFilters()
            .Include(p => p.ProductImages)
            .Where(p => p.IsDeleted && p.DeletedAt < cutoff && p.ProductImages.Any())
            .AsSplitQuery()
            .ToListAsync(cancellationToken);
        files.AddRange(products.SelectMany(p => p.RemoveImages()).Select(file => (ImageFolder.Products, file)));

        if (files.Count == 0)
            return 0;

        // Forget the files first: if saving fails they are still referenced, so they must stay on disk.
        await db.SaveChangesAsync(cancellationToken);
        foreach (var (folder, fileName) in files)
            storage.Delete(folder, fileName);

        return files.Count;
    }
}
