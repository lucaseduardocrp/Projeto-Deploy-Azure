using DevLearning.Domain.Entities;
using DevLearning.Domain.Interfaces;
using DevLearning.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace DevLearning.Infrastructure.Repositories
{
    public class RankingRepository : IRankingRepository
    {
        ApplicationDbContext _context;

        public RankingRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<RankingEntity>> GetRankings()
        {
            return await _context.Rankings.ToListAsync();
        }
    }
}
