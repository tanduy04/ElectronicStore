using ElectronicStore.Domain.Common;

namespace ElectronicStore.Domain.Entities;

/// <summary>A frequently asked question; the chatbot also answers from these.</summary>
public class QuestionAndAnswer : SoftDeletableEntity
{
    private QuestionAndAnswer()
    {
    }

    public int Id { get; private set; }

    public string? Question { get; private set; }

    public string? Answer { get; private set; }

    public static QuestionAndAnswer Create(string question, string answer)
    {
        var qna = new QuestionAndAnswer();
        qna.Update(question, answer);
        return qna;
    }

    public void Update(string question, string answer)
    {
        Question = Guard.NotBlank(question, nameof(question));
        Answer = Guard.NotBlank(answer, nameof(answer));
    }
}
