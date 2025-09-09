using Microsoft.EntityFrameworkCore;
using EF_core_task1.models;

namespace EF_core_task1.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Project> Projects { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=.;Database=EF_core_task1_DB;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Project>(entity =>
            {
                // Identity (10,10)
                entity.Property(e => e.Id)
                      .UseIdentityColumn(seed: 10, increment: 10);

                // Default value for Name
                entity.Property(e => e.Name)
                      .HasDefaultValue("Ourproject");
            });
        }
    }
}
