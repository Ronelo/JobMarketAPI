using JobMarketAPI.Models;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.Contracts;

namespace JobMarketAPI.Data
{
    public class AppDbContext: DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Job> Job { get; set; }
        public DbSet<Customer>  Customer { get; set; }
        public DbSet<Contractor> Contractor { get; set; }
        public DbSet<JobOffer> JobOffer { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customer>()
                .HasIndex(c => c.LastName)
                .HasDatabaseName("IX_Customer_LastName");

            modelBuilder.Entity<Contractor>()
                .HasIndex(c => c.Name)
                .HasDatabaseName("IX_Contractor_Name");

            // Constraints
            modelBuilder.Entity<Job>()
                .Property(j => j.Budget)
                .HasPrecision(18, 2);

            modelBuilder.Entity<JobOffer>()
                .Property(jo => jo.Price)
                .HasPrecision(18, 2);

            base.OnModelCreating(modelBuilder);
        }
    }
}
