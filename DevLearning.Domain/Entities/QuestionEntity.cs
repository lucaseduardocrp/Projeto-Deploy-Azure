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

        public QuestionEntity(int id, string title, string subtitle, string imageUrl)
        {
            this.Id = id;
            Title = title;
            ImageUrl = imageUrl;
            Subtitle = subtitle;
        }

        public QuestionEntity(string title, string subtitle, string imageUrl)
        {
            Title = title;
            ImageUrl = imageUrl;
            Subtitle = subtitle;
        }

        public void Update(string title, string subtitle, string imageUrl)
        {
            Title = title;
            ImageUrl = imageUrl;
            Subtitle = subtitle;
        }
    }
}
