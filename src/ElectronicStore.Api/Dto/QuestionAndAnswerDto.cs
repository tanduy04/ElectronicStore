namespace ElectronicStore.Api.Dto;

/// <summary>JSON body for creating or updating a question; validated by the use case.</summary>
public sealed class QuestionAndAnswerDto
{
    public string? Question { get; set; }

    public string? Answer { get; set; }
}
