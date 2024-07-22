using DevLearning.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DevLearning.Infrastructure.EntitiesConfiguration
{
    public class UserEntityConfiguration : IEntityTypeConfiguration<UserEntity>
    {
        public void Configure(EntityTypeBuilder<UserEntity> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(p => p.Username).HasMaxLength(30).IsRequired();
            builder.Property(p => p.Email).HasMaxLength(256).IsRequired();
            builder.Property(p => p.Password).HasMaxLength(256).IsRequired();
            builder.Property(p => p.Level).IsRequired();
            builder.Property(p => p.Experience).IsRequired();
            builder.Property(p => p.Medals).IsRequired();
            builder.Property(p => p.CoffeeStack).IsRequired();
            builder.Property(p => p.Score).IsRequired();
        }
    }
}
