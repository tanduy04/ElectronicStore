using System.Linq.Expressions;
using ElectronicStore.Application.Common.Results;
using ElectronicStore.Domain.Entities;
using FluentValidation;

namespace ElectronicStore.Application.Features.QuestionAndAnswers;

public sealed record QuestionAndAnswerResponse(int Id, string? Question, string? Answer);

internal static class QuestionAndAnswerMappings
{
    public static readonly Expression<Func<QuestionAndAnswer, QuestionAndAnswerResponse>> ToResponse =
        q => new QuestionAndAnswerResponse(q.Id, q.Question, q.Answer);
}

internal static class QuestionAndAnswerErrors
{
    public static readonly Error NotFound =
        Error.NotFound("QuestionAndAnswer.NotFound", "Question and Answer not found.");
}

/// <summary>Rules shared by create and update, sized to the table.</summary>
internal static class QuestionAndAnswerValidation
{
    public static void QuestionRules<T>(this IRuleBuilder<T, string?> rule) => rule.NotEmpty().MaximumLength(500);

    public static void AnswerRules<T>(this IRuleBuilder<T, string?> rule) => rule.NotEmpty();
}
