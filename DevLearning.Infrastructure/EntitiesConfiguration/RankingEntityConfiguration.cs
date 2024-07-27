using DevLearning.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DevLearning.Infrastructure.EntitiesConfiguration
{
    public class RankingEntityConfiguration : IEntityTypeConfiguration<RankingEntity>
    {
        public void Configure(EntityTypeBuilder<RankingEntity> builder) 
        { 
            builder.HasKey(x => x.Id);
        }
    }
}
