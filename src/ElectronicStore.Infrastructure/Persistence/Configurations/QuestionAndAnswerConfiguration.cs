using ElectronicStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElectronicStore.Infrastructure.Persistence.Configurations;

public class QuestionAndAnswerConfiguration : IEntityTypeConfiguration<QuestionAndAnswer>
{
    public void Configure(EntityTypeBuilder<QuestionAndAnswer> builder)
    {
        builder.HasKey(e => e.Id).HasName("PK__Question__3214EC07FB6FED6A");

        builder.ToTable("QuestionAndAnswer");

        builder.Property(e => e.Question).HasMaxLength(500);
    }
}
