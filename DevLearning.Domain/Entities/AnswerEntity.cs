namespace DevLearning.Domain.Entities
{
    public sealed class AnswerEntity : Entity
    {
        public string Answer { get; private set; }
        public bool Correct { get; private set; }
        public int QuestionId { get; private set; }
        public QuestionEntity Question { get; private set; }
    }
}
