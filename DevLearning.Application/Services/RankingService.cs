using AutoMapper;
using DevLearning.Application.DTOs;
using DevLearning.Application.Interfaces;
using DevLearning.Domain.Interfaces;

namespace DevLearning.Application.Services
{
    public class RankingService : IRankingService
    {
        private readonly IRankingRepository _rankingRepository;
        private readonly IMapper _mapper;

        public RankingService(IRankingRepository rankingRepository, IMapper mapper)
        {
            _rankingRepository = rankingRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<RankingDto>> GetRankings()
        {
            var rankingEntity = await _rankingRepository.GetRankings();
            return _mapper.Map<IEnumerable<RankingDto>>(rankingEntity);
        }
    }
}
