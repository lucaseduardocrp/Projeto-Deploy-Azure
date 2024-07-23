namespace DevLearning.Domain.Entities
{
    public sealed class CategoryEntity : Entity
    {
        public string Name { get; private set; }
        public int CourseId { get; private set; }
        public ICollection<CourseEntity> Courses { get; private set; }
    }
}
