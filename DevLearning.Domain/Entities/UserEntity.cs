namespace DevLearning.Domain.Entities
{
    public sealed class UserEntity : Entity
    {
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public byte[]? PasswordHash { get; set; }
        public byte[]? PasswordSalt { get; set; }
        public string? ImageUrl { get; set; }
        public int Experience { get; set; }
        public int Level { get; set; }
        public int CoffeeStack { get; set; }
        public int Medals { get; set; }
        public int Score { get; set; }
        public int PlayChances { get; set; }
        public DateTime LastPlayTime { get; set; } = DateTime.MinValue;
        public RankingEntity? Ranking { get; set; }
        public ICollection<CourseEntity>? Courses { get; set; }

        public UserEntity()
        {
            PasswordHash = new byte[32];
            PasswordSalt = new byte[32];
        }

        public void DecodePassword(byte[] passwordHash, byte[] passwordSalt)
        {
            PasswordHash = passwordHash;
            PasswordSalt = passwordSalt;
        }

        public void CheckAndRecoverPlayChances()
        {
            DateTime now = DateTime.UtcNow;
            TimeSpan timeSinceLastPlay = now - LastPlayTime;


            if (timeSinceLastPlay >= TimeSpan.FromMinutes(1) && PlayChances < 10)
            {
                PlayChances++;
                LastPlayTime = now;
            }
            else
            {
                TimeSpan timeRemaning = TimeSpan.FromMinutes(30) - timeSinceLastPlay;
            }
        }
    }
}
