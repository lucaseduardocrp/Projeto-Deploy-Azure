using DevLearning.Domain.Entities;

namespace DevLearning.Application.DTOs
{
    public class RankingDto
    {
        public ICollection<UserEntity> Users { get; set; }
    }
}
