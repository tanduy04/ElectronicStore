using ElectronicStore.Application.Common.Results;

namespace ElectronicStore.Application.Features.Chatbot;

public static class ChatbotErrors
{
    public static readonly Error Unavailable =
        Error.Unavailable("Chatbot.Unavailable", "The chatbot cannot answer right now, please try again later.");

    public static readonly Error KnowledgeSourceNotFound =
        Error.NotFound("Chatbot.KnowledgeSourceNotFound", "The Q&A file to index was not found.");
}
