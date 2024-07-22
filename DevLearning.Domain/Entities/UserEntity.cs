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

        public UserEntity(Guid id, string username, string email, string password, string imageUrl,
            int playChances, int experience, int level, int coffeeStack, int medals, int score)
        {
            this.Id = id;
            Username = username;
            Email = email;
            Password = password;
            ImageUrl = imageUrl ?? string.Empty;
            PlayChances = playChances;
            Experience = experience;
            Level = level;
            CoffeeStack = coffeeStack;
            Medals = medals;
            Score = score;
        }

        public UserEntity(string username, string email, string password, string imageUrl, int playChances = 0,
            int experience = 0, int level = 0, int coffeeStack = 0, int medals = 0, int score = 0)
        {
            Username = username;
            Email = email;
            Password = password;
            ImageUrl = imageUrl ?? string.Empty;
            PlayChances = playChances;
            Experience = experience;
            Level = level;
            CoffeeStack = coffeeStack;
            Medals = medals;
            Score = score;
        }

        public void Update(string username, string email, string password, string imageUrl, int playChances,
            int experience, int level, int coffeeStack, int medals, int score)
        {
            Username = username;
            Email = email;
            Password = password;
            ImageUrl = imageUrl ?? string.Empty;
            PlayChances = playChances;
            Experience = experience;
            Level = level;
            CoffeeStack = coffeeStack;
            Medals = medals;
            Score = score;
        }
    }
}
