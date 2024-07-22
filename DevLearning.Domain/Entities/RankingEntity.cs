
namespace DevLearning.Domain.Entities
{
    public sealed class RankingEntity : Entity
    {
        public ICollection<UserEntity> Users { get; private set; }
    }
}
