using ElectronicStore.Application.Abstractions.Data;
using Microsoft.EntityFrameworkCore;

namespace ElectronicStore.Application.Features.Chatbot;

internal sealed record CatalogItem(int Id, string Name);

internal sealed record FaqItem(string? Question, string? Answer);

/// <summary>What the model needs to know about the store to turn names into filters.</summary>
internal sealed record ChatCatalog(
    IReadOnlyList<CatalogItem> Brands, IReadOnlyList<CatalogItem> Categories, IReadOnlyList<FaqItem> Faq)
{
    public static async Task<ChatCatalog> LoadAsync(IAppDbContext db, bool withFaq, CancellationToken cancellationToken)
    {
        var brands = await db.Brands
            .AsNoTracking()
            .Where(b => b.IsActive)
            .Select(b => new CatalogItem(b.BrandId, b.BrandName))
            .ToListAsync(cancellationToken);

        var categories = await db.Categories
            .AsNoTracking()
            .Where(c => c.IsActive)
            .Select(c => new CatalogItem(c.CategoryId, c.CategoryName))
            .ToListAsync(cancellationToken);

        var faq = withFaq
            ? await db.QuestionAndAnswers
                .AsNoTracking()
                .Select(q => new FaqItem(q.Question, q.Answer))
                .ToListAsync(cancellationToken)
            : [];

        return new ChatCatalog(brands, categories, faq);
    }
}
