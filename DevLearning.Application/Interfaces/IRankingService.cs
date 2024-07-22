using DevLearning.Application.DTOs;

namespace DevLearning.Application.Interfaces
{
    public interface IRankingService
    {
        Task<IEnumerable<RankingDto>> GetRankings();
    }
}
