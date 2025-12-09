using Microsoft.AspNetCore.SignalR;

namespace pw091225_kbe2c;


public class TestEntity
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public Guid? UserId { get; set; }
    public UserEntity? User { get; set; }
    public List<QuestionEntity> Questions { get; set; }
    public List<AttemptEntity>? Attempts { get; set; }
}