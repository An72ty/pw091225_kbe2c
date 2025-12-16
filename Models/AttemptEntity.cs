using Microsoft.EntityFrameworkCore.Update.Internal;

namespace pw091225_kbe2c;

public class AttemptEntity 
{
    public Guid Id { get; set; }
    public bool IsDone { get; set; }
    public Guid? TestId { get; set; }
    public Guid? UserId { get; set; }
    public TestEntity? Test { get; set; }
    public UserEntity? User { get; set; }
    public List<AnswerEntity>? Answers { get; set; }
}