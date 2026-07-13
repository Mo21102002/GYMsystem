using GYMsystem.Dal.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GYMsystem.DbContext
{
    public class GYMDbcontext : IdentityDbContext<ApplicationUser>
    {
        public GYMDbcontext(DbContextOptions<GYMDbcontext> options)
            : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Server=MO21102002\\SQL2019;Database=GYMsystem;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ApplicationUser>()
                .ToTable("Hamada");

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(GYMDbcontext).Assembly);

            modelBuilder.Entity<ApplicationUser>().ToTable("Hamda");
        }

        public DbSet<Plan> Plans { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<HealthRecort> HealthRecorts { get; set; }
        public DbSet<MemberShip> MemberShips { get; set; }
    }
}