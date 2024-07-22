using DevLearning.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DevLearning.Infrastructure.EntitiesConfiguration
{
    public class AnswerEntityConfiguration : IEntityTypeConfiguration<AnswerEntity>
    {
        public void Configure(EntityTypeBuilder<AnswerEntity> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(p => p.Answer).HasMaxLength(256).IsRequired();
        }
    }
}
