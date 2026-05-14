using Microsoft.EntityFrameworkCore;
using MVCProjectG03.Models;
using System.Runtime.CompilerServices;

namespace MVCProjectG03.DbContexts
{
    public class GYMDbContext :DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer($"Server=.;Database=GYMDB03;Trusted_Connection=True;TrustServerCertificate=True");
        }
        public DbSet<Plan> Plans { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           modelBuilder.ApplyConfiguration<Plan>(new Configurations.PlanConfigurations());
        }
    }
}
