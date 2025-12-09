using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace pw091225_kbe2c;

public class AttemptConfig : IEntityTypeConfiguration<AttemptEntity>
{
    public void Configure(EntityTypeBuilder<AttemptEntity> builder)
    {
        builder.HasKey(tr => tr.Id);
        builder.HasOne(tr => tr.Test).WithMany(t => t.Attempts).HasForeignKey(tr => tr.TestId);
        builder.HasOne(tr => tr.User).WithMany(u => u.Attempts).HasForeignKey(tr => tr.UserId);
        builder.HasMany(tr => tr.Answers).WithOne(a => a.Attempt);
    }
}