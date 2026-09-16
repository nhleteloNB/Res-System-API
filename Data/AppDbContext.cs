using Microsoft.EntityFrameworkCore;
using ResAPI.Models;

namespace ResAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

        public DbSet<User> Users => Set<User>();


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //User - unique Username
            modelBuilder.Entity<User>()
                .HasIndex(c => c.Username)
                .IsUnique();
            
            //User - unique phone Number
            modelBuilder.Entity<User>()
                .HasIndex(c => c.PhoneNumber)
                .IsUnique();
            //Enum
            modelBuilder.Entity<User>()
                .Property(c => c.Role)
                .HasConversion<string>();

            // Enum
            modelBuilder.Entity<User>()
                .Property(n => n.Trade)
                .HasConversion<string>();

        }
    }
}