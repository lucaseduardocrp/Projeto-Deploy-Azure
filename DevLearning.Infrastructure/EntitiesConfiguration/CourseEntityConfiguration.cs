using DevLearning.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DevLearning.Infrastructure.EntitiesConfiguration
{
    public class CourseEntityConfiguration : IEntityTypeConfiguration<CourseEntity>
    {
        public void Configure(EntityTypeBuilder<CourseEntity> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(p => p.Name).HasMaxLength(256).IsRequired();
            builder.Property(p => p.Dificulty).IsRequired();

            builder.HasOne(e => e.Category).WithMany(e => e.Courses).HasForeignKey(e => e.CategoryId);
            builder.HasMany(e => e.Users).WithMany(e => e.Courses);
        }
    }
}


