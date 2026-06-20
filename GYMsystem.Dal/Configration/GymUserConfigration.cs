using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GYMsystem.Dal.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace GYMsystem.Dal.Configration
{
    public class GymUserConfigration<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(X => X.Name)
                   .HasColumnType("varchar")
                   .HasMaxLength(50);
            builder.Property(X => X.Email)
                   .HasColumnType("varchar")
                   .HasMaxLength(100);
            builder.Property(X => X.PhoneNumber)
                   .HasColumnType("varchar")
                   .HasMaxLength(11);
            builder.HasIndex(X => X.Email)
                   .IsUnique();
            builder.HasIndex(X => X.PhoneNumber)
                   .IsUnique();
            builder.OwnsOne(builder => builder.Address, addressBuilder =>
                {
                    addressBuilder.Property(A => A.Street).HasColumnName("Street").HasColumnType("varchar").HasMaxLength(100);
                    addressBuilder.Property(A => A.City).HasColumnName("City").HasColumnType("varchar").HasMaxLength(100);
                    addressBuilder.Property(A => A.BuildingNumber).HasColumnName("BuildingNumber");
                });
            builder.ToTable(Tb =>
            {
                Tb.HasCheckConstraint("DateOfBirthCheck",
                    "DATEDIFF(year, DateofBirth, GETDATE()) >= 16");
            });
            builder.Property(X => X.CreatedAt)
                   .HasDefaultValueSql("GETDATE()");
        }
    }
}
