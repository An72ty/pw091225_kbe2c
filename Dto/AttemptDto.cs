namespace pw091225_kbe2c;

public class AttemptDto
{
    public Guid Id { get; set; }
    public virtual TestEntity Test { get; set; }
    public virtual UserEntity User { get; set; }
    public virtual List<AnswerEntity>? Answers { get; set; }
}