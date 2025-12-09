using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace pw091225_kbe2c;

public class UserConfig : IEntityTypeConfiguration<UserEntity>
{
    public void Configure(EntityTypeBuilder<UserEntity> builder)
    {
        builder.HasKey(u => u.Id);
        builder.Property(u => u.Name).HasMaxLength(50);
        builder.HasIndex(u => u.Name).IsUnique();
        builder.Property(u => u.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
        builder.HasMany(u => u.Tests).WithOne(t => t.User);
        builder.HasMany(u => u.Attempts).WithOne(tr => tr.User);
    }
}