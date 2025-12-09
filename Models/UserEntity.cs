namespace pw091225_kbe2c;

public class UserEntity
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string PasswordHash { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public List<AttemptEntity>? Attempts { get; set; } = [];
    public List<TestEntity> Tests { get; set; } = [];
}