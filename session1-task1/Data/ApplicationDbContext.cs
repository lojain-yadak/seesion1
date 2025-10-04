using Microsoft.EntityFrameworkCore;
using session1_task1.Models;

namespace session1_task1.Data
{
    public class ApplicationDbContext : DbContext

    {
        public DbSet<Category> Categories { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

            optionsBuilder.UseSqlServer("Server=.;Database=MVC12;Trusted_Connection=True;TrustServerCertificate=True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Tariq 1" , Description="this is Tariq1"},
                new Category { Id = 2, Name = "Tariq 2", Description = "this is Tariq2" },
                new Category { Id = 3, Name = "Tariq 3" , Description = "this is Tariq3" }
                );

        }

    }
}