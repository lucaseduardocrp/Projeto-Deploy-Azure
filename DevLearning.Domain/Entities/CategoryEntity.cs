namespace DevLearning.Domain.Entities
{
    public sealed class CategoryEntity : Entity
    {
        public string Name { get; private set; }
        public int CourseId { get; private set; }
        public ICollection<CourseEntity> Courses { get; private set; }

        public CategoryEntity(string name)
        {
            Name = name;
        }

        public CategoryEntity(int id, string name)
        {
            this.Id = id;
            Name = name;
        }

        public void Update(string name)
        {
            Name = name;
        }


    }
}
