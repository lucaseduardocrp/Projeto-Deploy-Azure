using DevLearning.Domain.Entities;

namespace DevLearning.Domain.Interfaces
{
    public interface IRankingRepository
    {
        Task<IEnumerable<RankingEntity>> GetRankings();
    }
}
