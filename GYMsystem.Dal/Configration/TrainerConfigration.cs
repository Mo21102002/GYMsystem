using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GYMsystem.Dal.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GYMsystem.Dal.Configration
{
    public class TrainerConfigration :  GymUserConfigration<Trainer> ,IEntityTypeConfiguration<Trainer>
    {
        public void Configure(EntityTypeBuilder<Trainer> builder)
        {
            builder.Property(M => M.CreatedAt)
                   .HasColumnName("HireDate");

            base.Configure(builder);

        }
    }
}
