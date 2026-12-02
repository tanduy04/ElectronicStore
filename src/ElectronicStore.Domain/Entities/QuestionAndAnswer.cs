using ElectronicStore.Domain.Common;

namespace ElectronicStore.Domain.Entities;

public class QuestionAndAnswer : SoftDeletableEntity
{
    public int Id { get; set; }

    public string? Question { get; set; }

    public string? Answer { get; set; }
}
