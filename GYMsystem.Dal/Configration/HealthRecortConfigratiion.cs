using GYMsystem.Dal.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GYMsystem.Dal.Configration
{
    public class HealthRecortConfig : IEntityTypeConfiguration<HealthRecort>
    {
        public void Configure(EntityTypeBuilder<HealthRecort> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Weight)
                   .HasPrecision(5, 2);

            builder.Property(x => x.Height)
                   .HasPrecision(5, 2);

            builder.Property(x => x.BloodType)
                   .HasMaxLength(5)
                   .IsRequired();

            builder.Property(x => x.note)
                   .HasMaxLength(250);

            builder.HasOne(x => x.Member)
       .WithOne(x => x.HealthRecort)
       .HasForeignKey<HealthRecort>(x => x.MemberId);
        }
    }
}