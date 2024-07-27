
namespace DevLearning.Domain.Entities
{
    public sealed class RankingEntity : Entity
    {
        public int UserId { get; private set; }
        public ICollection<UserEntity> Users { get; private set; }
    }
}
