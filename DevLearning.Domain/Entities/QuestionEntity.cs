namespace DevLearning.Domain.Entities
{
    public sealed class QuestionEntity : Entity
    {
        public string Title { get; private set; }
        public string? Subtitle { get; private set; }
        public string? ImageUrl { get; private set; }
        public ICollection<AnswerEntity> Answers { get; private set; }
        public int CourseId { get; private set; }
        public CourseEntity Course { get; private set; }
    }
}
