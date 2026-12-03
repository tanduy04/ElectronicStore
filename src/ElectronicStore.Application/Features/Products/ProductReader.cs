using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Identity;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Pagination;
using ElectronicStore.Application.Features.FlashSales;
using ElectronicStore.Application.Features.ProductReviews;
using ElectronicStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Products;

/// <summary>
/// Reads products as the storefront shows them. Prices, ratings, sales, images and reviews come
/// from one projection, so a page costs the same few queries whatever its size.
/// </summary>
internal sealed class ProductReader(IAppDbContext db, IImageStorage images, ICurrentUser user, TimeProvider clock)
{
    public async Task<PageResponse<ProductResponse>> GetPageAsync(
        IQueryable<Product> products,
        string? sortBy,
        string? sortOrder,
        IPagedQuery paging,
        CancellationToken cancellationToken)
    {
        var page = await Project(products.SortBy(sortBy, sortOrder)).ToPagedListAsync(paging, cancellationToken);
        return PageResponse<ProductResponse>.From(page.Map(ToResponse));
    }

    public async Task<ProductResponse?> FindAsync(int productId, CancellationToken cancellationToken)
    {
        var row = await Project(db.Products.Where(p => p.ProductId == productId)).FirstOrDefaultAsync(cancellationToken);
        return row is null ? null : ToResponse(row);
    }

    private IQueryable<ProductRow> Project(IQueryable<Product> products)
    {
        var onSale = FlashSaleRules.OnSaleAt(clock.GetLocalNow().DateTime);
        var showCostPrice = user.IsStaff();

        return products
            .AsNoTracking()
            .Select(p => new ProductRow
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName,
                Description = p.Description,
                CostPrice = showCostPrice ? p.CostPrice : null,
                SellPrice = p.FlashSaleItems.AsQueryable().Where(onSale).Select(i => (decimal?)i.SellPrice)
                    .FirstOrDefault() ?? p.SellPrice,
                Maintenance = p.Maintenance,
                OriginalPrice = p.OriginalPrice,
                StockQuantity = p.StockQuantity,
                IsActive = p.IsActive,
                BrandId = p.BrandId,
                SupplierId = p.SupplierId,
                BrandName = p.Brand.BrandName,
                CategoryId = p.CategoryId,
                CategoryName = p.Category.CategoryName,
                ManufactureYear = p.ManufactureYear,
                AverageRating = p.ProductReviews.Where(r => r.ParentId == null && r.IsActive)
                    .Average(r => (double?)r.Rating) ?? 0,
                AmountReview = p.ProductReviews.Count(r => r.ParentId == null),
                SoldQuantity = p.OrderDetails.Sum(d => (int?)d.Quantity) ?? 0,
                Reviews = p.ProductReviews
                    .Where(r => r.ParentId == null && r.IsActive)
                    .OrderByDescending(r => r.CreatedAt)
                    .Select(r => new ProductReviewResponse(
                        r.ReviewId,
                        p.ProductName,
                        r.FullName,
                        r.Phone,
                        r.Rating,
                        r.ParentId,
                        r.Content,
                        p.ProductReviews
                            .Where(reply => reply.ParentId == r.ReviewId)
                            .OrderByDescending(reply => reply.CreatedAt)
                            .Select(reply => new ReviewReplyResponse(
                                reply.ReviewId, r.ReviewId, reply.FullName, reply.Content, reply.CreatedAt))
                            .FirstOrDefault(),
                        r.CreatedAt,
                        r.IsActive))
                    .ToList(),
                Images = p.ProductImages
                    .OrderBy(i => i.ImageId)
                    .Select(i => new ImageRow(i.UrlProductImage, i.ImageMain))
                    .ToList(),
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt
            })
            .AsSplitQuery();
    }

    private ProductResponse ToResponse(ProductRow row) => new()
    {
        ProductId = row.ProductId,
        ProductName = row.ProductName,
        Description = ProductDescription.Parse(row.Description),
        CostPrice = row.CostPrice,
        SellPrice = row.SellPrice,
        Maintenance = row.Maintenance,
        OriginalPrice = row.OriginalPrice,
        StockQuantity = row.StockQuantity,
        IsActive = row.IsActive,
        BrandId = row.BrandId,
        SupplierId = row.SupplierId,
        BrandName = row.BrandName,
        CategoryId = row.CategoryId,
        CategoryName = row.CategoryName,
        ManufactureYear = row.ManufactureYear,
        AverageRating = row.AverageRating,
        AmountReview = row.AmountReview,
        SoldQuantity = row.SoldQuantity,
        ProductReview = row.Reviews.Count == 0 ? null : row.Reviews,
        MainImage = row.Images.FirstOrDefault(i => i.IsMain) is { } main ? ImageUrl(main) : null,
        SubImages = row.Images.Where(i => !i.IsMain).Select(ImageUrl).ToList(),
        CreatedAt = row.CreatedAt,
        UpdatedAt = row.UpdatedAt
    };

    private string ImageUrl(ImageRow image) => images.GetUrl(ImageFolder.Products, image.FileName);

    private sealed record ImageRow(string FileName, bool IsMain);

    private sealed class ProductRow
    {
        public int ProductId { get; init; }
        public string ProductName { get; init; } = null!;
        public string Description { get; init; } = null!;
        public decimal? CostPrice { get; init; }
        public decimal SellPrice { get; init; }
        public int Maintenance { get; init; }
        public decimal OriginalPrice { get; init; }
        public int StockQuantity { get; init; }
        public bool IsActive { get; init; }
        public int BrandId { get; init; }
        public int? SupplierId { get; init; }
        public string BrandName { get; init; } = null!;
        public int CategoryId { get; init; }
        public string CategoryName { get; init; } = null!;
        public int ManufactureYear { get; init; }
        public double AverageRating { get; init; }
        public int AmountReview { get; init; }
        public int SoldQuantity { get; init; }
        public List<ProductReviewResponse> Reviews { get; init; } = [];
        public List<ImageRow> Images { get; init; } = [];
        public DateTime CreatedAt { get; init; }
        public DateTime? UpdatedAt { get; init; }
    }
}
