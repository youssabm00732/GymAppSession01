using GymApp.Configurations;
using GymApp.Models;
using Microsoft.EntityFrameworkCore;

namespace GymApp.Contexts
{
    public class GymDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server =. ;database=GymDb ;trusted_Connection=true ;trustServerCertificate=true");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration<Plan>(new PlanConfugurations());
        }

        #region DbSets 
        public DbSet<Plan> Plans { get; set; }
        #endregion
    }
}
