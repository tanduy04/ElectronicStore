namespace ElectronicStore.Application.Common.Caching;

/// <summary>Groups of cached data; a command drops every group whose data it changes.</summary>
public static class CacheTags
{
    public const string Brands = "brands";
    public const string Categories = "categories";
    public const string Banners = "banners";
    public const string Suppliers = "suppliers";
    public const string Products = "products";
    public const string QuestionAndAnswers = "question-and-answers";

    public static readonly IReadOnlyCollection<string> All =
        [Brands, Categories, Banners, Suppliers, Products, QuestionAndAnswers];
}
