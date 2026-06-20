using GYMsystem.Dal.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GYMsystem.Dal.Configration
{
    public class MemberShipConfigation : IEntityTypeConfiguration<MemberShip>
    {
        public void Configure(EntityTypeBuilder<MemberShip> builder)
        {
            builder.HasKey(M => M.Id);

            builder.Property(M => M.CreatedAt)
                   .HasColumnName("Startdate")
                   .HasDefaultValueSql("GETDATE()");

            builder.HasOne(M => M.Member)
                   .WithMany(MB => MB.Plans)
                   .HasForeignKey(M => M.MemberId);

            builder.HasOne(M => M.Plan)
       .WithMany(P => P.MemberShips)
       .HasForeignKey(M => M.PlanId);
        }
    }
}