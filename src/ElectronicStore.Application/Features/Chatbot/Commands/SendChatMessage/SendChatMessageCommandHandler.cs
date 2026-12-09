using ElectronicStore.Application.Abstractions.Chat;
using ElectronicStore.Application.Abstractions.Data;
using ElectronicStore.Application.Abstractions.Storage;
using ElectronicStore.Application.Common.Results;
using MediatR;

namespace ElectronicStore.Application.Features.Chatbot.Commands.SendChatMessage;

internal sealed class SendChatMessageCommandHandler(
    IAppDbContext db, IImageStorage images, IChatModel model, IChatHistory chatHistory, TimeProvider clock)
    : IRequestHandler<SendChatMessageCommand, Result<ChatReply>>
{
    /// <summary>How many earlier messages the model sees.</summary>
    private const int PromptHistory = 10;

    /// <summary>How many messages are kept, so the session stays small.</summary>
    private const int StoredHistory = 50;

    public async Task<Result<ChatReply>> Handle(SendChatMessageCommand request, CancellationToken cancellationToken)
    {
        var history = chatHistory.Load();
        var recent = history.TakeLast(PromptHistory).ToList();
        var catalog = await ChatCatalog.LoadAsync(db, withFaq: true, cancellationToken);

        var intent = ChatIntent.Parse(await model.GenerateAsync(ChatPrompts.Intent(catalog, recent, request.Message), cancellationToken));
        if (intent is null)
            return ChatbotErrors.Unavailable;

        var reply = intent.IsProductQuery
            ? await RecommendAsync(intent, recent, request.Message, cancellationToken)
            : new ChatReply(string.IsNullOrWhiteSpace(intent.Message) ? ChatPrompts.Greeting : intent.Message, null);

        var now = clock.GetLocalNow().DateTime;
        chatHistory.Save(history
            .Append(new ChatMessage(ChatRoles.User, request.Message, null, now))
            .Append(new ChatMessage(ChatRoles.Model, reply.Message, reply.Products, now))
            .TakeLast(StoredHistory)
            .ToList());

        return reply;
    }

    private async Task<ChatReply> RecommendAsync(
        ChatIntent intent, IReadOnlyList<ChatMessage> recent, string question, CancellationToken cancellationToken)
    {
        var products = await db.FindProductsAsync(images, intent, cancellationToken);
        if (products.Count == 0)
            return new ChatReply(ChatPrompts.NoProducts, products);

        var message = await model.GenerateAsync(ChatPrompts.ProductReply(recent, question, products), cancellationToken);
        return new ChatReply(message ?? ChatPrompts.FoundProducts(products.Count), products);
    }
}
