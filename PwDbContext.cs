using Microsoft.EntityFrameworkCore;

namespace pw091225_kbe2c;

public class PwDbContext(DbContextOptions<PwDbContext> options) : DbContext(options)
{
    public DbSet<AnswerEntity> Answers { get; set; }
    public DbSet<QuestionEntity> Questions { get; set; }
    public DbSet<TestEntity> Tests { get; set; }
    public DbSet<AttemptEntity> Attempts { get; set; }
    public DbSet<UserEntity> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new AnswerConfig());
        modelBuilder.ApplyConfiguration(new QuestionConfig());
        modelBuilder.ApplyConfiguration(new TestConfig());
        modelBuilder.ApplyConfiguration(new AttemptConfig());
        modelBuilder.ApplyConfiguration(new UserConfig());
    }
}