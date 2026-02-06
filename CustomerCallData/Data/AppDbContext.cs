using CustomerCallData.Models;
using Microsoft.EntityFrameworkCore;

namespace CustomerCallData.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<CustomerCall> CustomerCalls { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ✅ This line helps confirm visibility during development
            var entityType = typeof(CustomerCall);

         //   modelBuilder.Entity<CustomerCall>().ToTable("CustomerCalls");
         //  modelBuilder.Entity<CustomerCall>().HasNoKey().ToView(null);


            // Optional: configure keys, relationships, etc.
        }

    }

}
