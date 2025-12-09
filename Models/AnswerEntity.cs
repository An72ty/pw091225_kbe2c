namespace pw091225_kbe2c;

public class AnswerEntity
{
    public Guid Id { get; set; }
    public string Text { get; set; }
    public Guid QuestionId { get; set; }
    public Guid? AttemptId { get; set; }
    public QuestionEntity Question { get; set; }
    public AttemptEntity? Attempt { get; set; }
}