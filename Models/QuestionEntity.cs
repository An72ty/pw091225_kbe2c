namespace pw091225_kbe2c;

public class QuestionEntity
{
    public Guid Id { get; set; }
    public string Text { get; set; }
    public Guid TestId { get; set; }
    public TestEntity Test { get; set; }
    public List<AnswerEntity> Answers { get; set; }
}