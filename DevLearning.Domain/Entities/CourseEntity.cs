namespace DevLearning.Domain.Entities
{
    public enum Dificulty
    {
        Easy,
        Medium,
        Hard
    }

    public sealed class CourseEntity : Entity
    {
        public string Name { get; private set; }
        public ICollection<string> Tags { get; private set; }
        public Dificulty Dificulty { get; private set; }
        public int CurrentPerformance { get; private set; }
        public bool Finished { get; private set; }
        public int QuestionId { get; private set; }
        public ICollection<QuestionEntity> Questions { get; private set; }
        public int CategoryId { get; private set; }
        public CategoryEntity? Category { get; private set; }
        public Guid UserId { get; private set; }
        public ICollection<UserEntity> Users { get; private set; }
    }
}
