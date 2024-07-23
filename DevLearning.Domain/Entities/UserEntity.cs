namespace DevLearning.Domain.Entities
{
    public sealed class UserEntity
    {
        public Guid Id { get; private set; }
        public string Username { get; private set; }
        public string Email { get; private set; }
        public string Password { get; private set; }
        public string? ImageUrl { get; private set; }
        public int PlayChances { get; private set; }
        public int Experience { get; private set; }
        public int Level { get; private set; }
        public int CoffeeStack { get; private set; }
        public int Medals { get; private set; }
        public int Score { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public int RankingId { get; private set; }
        public RankingEntity Ranking { get; private set; }
        public ICollection<CourseEntity> Courses { get; private set; }
    }
}
