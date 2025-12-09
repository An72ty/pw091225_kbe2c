using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace pw091225_kbe2c;

public class AnswerConfig : IEntityTypeConfiguration<AnswerEntity>
{
    public void Configure(EntityTypeBuilder<AnswerEntity> builder)
    {
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Text).HasMaxLength(1000);
        builder.HasOne(a => a.Question).WithMany(q => q.Answers).HasForeignKey(a => a.QuestionId);
        builder.HasOne(a => a.Attempt).WithMany(tr => tr.Answers).HasForeignKey(a => a.AttemptId);
    }
}