using Microsoft.EntityFrameworkCore;
using ResAPI.Models;

namespace ResAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

        public DbSet<User> Users => Set<User>();
        public DbSet<MaintenanceCategory> Categories => Set<MaintenanceCategory>();
        public DbSet<Unit> Units => Set<Unit>();
        public DbSet<MaintenanceRequest> MaintenanceRequests => Set<MaintenanceRequest>();
        public DbSet<LaundrySlot> LaundrySlots => Set<LaundrySlot>();
        public DbSet<LaundryRequest> LaundryRequests => Set<LaundryRequest>();
        public DbSet<Announcement> Announcements => Set<Announcement>();
        public DbSet<Information> Informations => Set<Information>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //Unique
            modelBuilder.Entity<User>()
                .HasIndex(c => c.Username)
                .IsUnique();
            
            modelBuilder.Entity<User>()
                .HasIndex(c => c.PhoneNumber)
                .IsUnique();

            modelBuilder.Entity<MaintenanceRequest>()
                .HasIndex(m => m.ReferenceNumber)
                .IsUnique();

            //Enum
            modelBuilder.Entity<User>()
                .Property(c => c.Role)
                .HasConversion<string>();

            modelBuilder.Entity<User>()
                .Property(n => n.Trade)
                .HasConversion<string>();

            modelBuilder.Entity<MaintenanceRequest>()
                .Property(m => m.Status)
                .HasConversion<string>();

            modelBuilder.Entity<LaundryRequest>()
                .Property(l => l.Status)
                .HasConversion<string>();

            modelBuilder.Entity<Announcement>()
                .Property(a => a.Category)
                .HasConversion<string>();
            
            modelBuilder.Entity<Information>()
                .Property(i => i.Section)
                .HasConversion<string>();
            
            // MaintenanceRequest -> Unit (many-to-one)
            modelBuilder.Entity<MaintenanceRequest>()
                .HasOne(m => m.Room)
                .WithMany(u => u.MaintenanceRequests)
                .HasForeignKey(m => m.UnitId)
                .OnDelete(DeleteBehavior.Restrict);

            // MaintenanceRequest -> Category (many-to-one)
            modelBuilder.Entity<MaintenanceRequest>()
                .HasOne(m => m.Category)
                .WithMany(c => c.MaintenanceRequests)
                .HasForeignKey(m => m.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // MaintenanceRequest -> Technician/User (many-to-one)
            modelBuilder.Entity<MaintenanceRequest>()
                .HasOne(m => m.Technician)
                .WithMany(u => u.AssignedRequests)
                .HasForeignKey(m => m.AssignedTechnicianId)
                .OnDelete(DeleteBehavior.SetNull);

            // LaundryRequest -> Unit (many-to-one)
            modelBuilder.Entity<LaundryRequest>()
                .HasOne(l => l.Unit)
                .WithMany(u => u.LaundryRequests)
                .HasForeignKey(l => l.UnitId)
                .OnDelete(DeleteBehavior.Restrict);

            // LaundryRequest -> LaundrySlot (many-to-one)
            modelBuilder.Entity<LaundryRequest>()
                .HasOne(l => l.LaundrySlot)
                .WithMany(s => s.LaundryRequests)
                .HasForeignKey(l => l.SlotId)
                .OnDelete(DeleteBehavior.SetNull);

            // LaundryRequest -> Washer/User (many-to-one)
            modelBuilder.Entity<LaundryRequest>()
            .HasOne(l => l.AssignedWasher)
            .WithMany(u => u.AssignedLaundryRequests)
            .HasForeignKey(l => l.AssignedWasherId)
            .OnDelete(DeleteBehavior.SetNull);

            // Announcement -> User (many-to-one)
            modelBuilder.Entity<Announcement>()
                .HasOne(a => a.CreatedByStaff)
                .WithMany(u => u.Announcements)
                .HasForeignKey(a => a.CreatedByStaffId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}