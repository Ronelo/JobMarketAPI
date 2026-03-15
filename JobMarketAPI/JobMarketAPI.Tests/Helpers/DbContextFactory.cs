using JobMarketAPI.Data;
using JobMarketAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace JobMarketAPI.Tests.Helpers
{
    public static class DbContextFactory
    {
        public static AppDbContext Create()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString()) // unique DB per test
                .Options;

            var context = new AppDbContext(options);

            // Optional: seed data
            context.Customer.AddRange(
                new Customer { Id = Guid.NewGuid(), FirstName = "Alice", LastName = "Smith" },
                new Customer { Id = Guid.NewGuid(), FirstName = "Bob", LastName = "Jones" }
            );

            context.SaveChanges();
            return context;
        }
    }
}