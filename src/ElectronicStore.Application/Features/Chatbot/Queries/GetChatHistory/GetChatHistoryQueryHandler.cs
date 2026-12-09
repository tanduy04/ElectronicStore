using ElectronicStore.Application.Abstractions.Chat;
using MediatR;

namespace ElectronicStore.Application.Features.Chatbot.Queries.GetChatHistory;

internal sealed class GetChatHistoryQueryHandler(IChatHistory history)
    : IRequestHandler<GetChatHistoryQuery, IReadOnlyList<ChatHistoryItem>>
{
    public Task<IReadOnlyList<ChatHistoryItem>> Handle(GetChatHistoryQuery request, CancellationToken cancellationToken)
    {
        IReadOnlyList<ChatHistoryItem> items = history.Load()
            .Select(m => new ChatHistoryItem(m.Role, m.Content, m.Products is { Count: > 0 } ? m.Products : null, m.Timestamp))
            .ToList();

        return Task.FromResult(items);
    }
}
