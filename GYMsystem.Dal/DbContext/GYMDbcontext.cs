using GYMsystem.Dal.Models;
using Microsoft.EntityFrameworkCore;
namespace GYMsystem.DbContext
{
    public class GYMDbcontext : Microsoft.EntityFrameworkCore.DbContext
    {
        public GYMDbcontext(DbContextOptions<GYMDbcontext> options) : base(options)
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
        public DbSet<Plan> Plans { get; set; } 
        public DbSet<GYMsystem.Dal.Models.Member> Members { get; set; } 
        public DbSet<GYMsystem.Dal.Models.Booking> Bookings { get; set; }
        public DbSet<GYMsystem.Dal.Models.Session> Sessions { get; set; } 
        public DbSet<GYMsystem.Dal.Models.Category> Categories { get; set; } 
        public DbSet<GYMsystem.Dal.Models.Trainer> Trainers { get; set; } 
        public DbSet<GYMsystem.Dal.Models.HealthRecort> HealthRecorts { get; set; } 
        public DbSet<GYMsystem.Dal.Models.MemberShip> MemberShips { get; set; } 
        
        

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(GYMDbcontext).Assembly);
            base.OnModelCreating(modelBuilder);
        }

    }
}
