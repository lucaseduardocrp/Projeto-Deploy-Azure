namespace DevLearning.Domain.Entities
{
    public sealed class UserEntity : Entity
    {
        public string Username { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;
        public byte[]? PasswordHash { get; private set; }
        public byte[]? PasswordSalt { get; private set; }
        public string? ImageUrl { get; private set; }
        public int PlayChances { get; private set; }
        public int Experience { get; private set; }
        public int Level { get; private set; }
        public int CoffeeStack { get; private set; }
        public int Medals { get; private set; }
        public int Score { get; private set; }
        public RankingEntity? Ranking { get; private set; }
        public ICollection<CourseEntity>? Courses { get; private set; }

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
    }
}
