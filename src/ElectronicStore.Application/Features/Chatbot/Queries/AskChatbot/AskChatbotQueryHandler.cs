using ElectronicStore.Application.Abstractions.Chat;
using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Storage;
using MediatR;

namespace ElectronicStore.Application.Features.Chatbot.Queries.AskChatbot;

internal sealed class AskChatbotQueryHandler(
    IAppDbContext db, IImageStorage images, IChatModel model, IVectorStore knowledgeBase, TimeProvider clock)
    : IRequestHandler<AskChatbotQuery, ChatbotAnswer>
{
    private const int ContextCount = 3;

    public async Task<ChatbotAnswer> Handle(AskChatbotQuery request, CancellationToken cancellationToken)
    {
        var started = clock.GetTimestamp();
        var catalog = await ChatCatalog.LoadAsync(db, withFaq: false, cancellationToken);
        var intent = ChatIntent.Parse(await model.GenerateAsync(ChatPrompts.Intent(catalog, [], request.Message), cancellationToken));

        if (intent is null)
            return Answer(ChatPrompts.NotUnderstood, [], null, isProductQuery: false);

        if (!intent.IsProductQuery)
        {
            var contexts = await knowledgeBase.SearchAsync(request.Message, ContextCount, cancellationToken);
            var answer = await model.GenerateAsync(ChatPrompts.FaqAnswer(request.Message, contexts), cancellationToken);
            return Answer(answer ?? ChatPrompts.CannotAnswer, contexts, null, isProductQuery: false);
        }

        var products = await db.FindProductsAsync(images, intent, cancellationToken);
        var message = products.Count == 0
            ? ChatPrompts.NoProducts
            : await model.GenerateAsync(ChatPrompts.ProductReply([], request.Message, products), cancellationToken)
              ?? ChatPrompts.FoundProducts(products.Count);
        return Answer(message, [], products, isProductQuery: true);

        ChatbotAnswer Answer(string text, IReadOnlyList<KnowledgeMatch> contexts, IReadOnlyList<ChatProduct>? found, bool isProductQuery) =>
            new(text, contexts, found, isProductQuery, (long)clock.GetElapsedTime(started).TotalMilliseconds);
    }
}
