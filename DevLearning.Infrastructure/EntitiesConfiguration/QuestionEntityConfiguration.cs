using DevLearning.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DevLearning.Infrastructure.EntitiesConfiguration
{
    public class QuestionEntityConfiguration : IEntityTypeConfiguration<QuestionEntity>
    {
        public void Configure(EntityTypeBuilder<QuestionEntity> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(p => p.Title).HasMaxLength(256).IsRequired();
            builder.Property(p => p.Subtitle).HasMaxLength(256);

            builder.HasMany(e => e.Answers).WithOne(e => e.Question).HasForeignKey(e => e.QuestionId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(e => e.Course).WithMany(e => e.Questions).HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}