using ChatBotAcaciaAPI.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace ChatBotAcaciaAPI.DBContext
{
    public class SystemContext:DbContext
    {
        public SystemContext(DbContextOptions<SystemContext> options) : base(options){}
        public DbSet<User> Users { get; set; }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<SuperAdmin> SuperAdmins { get; set; }
        public DbSet<WspUser> WspUsers { get; set; }
        public DbSet<Enterprise> Enterprises { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasDiscriminator(u => u.UserType);

            // Relationships
            modelBuilder.Entity<Enterprise>()
                .HasMany(e => e.Admins)
                .WithOne(a => a.Enterprise)
                .HasForeignKey(a => a.EnterpriseId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Enterprise>()
                .HasMany(e => e.WspUsers)
                .WithOne(a => a.Enterprise)
                .HasForeignKey(a => a.EnterpriseId)
                .OnDelete(DeleteBehavior.Cascade);

            // Unique constraints
            modelBuilder.Entity<Enterprise>()
                .HasIndex(e => e.TaxIdentifier)
                .IsUnique();
            modelBuilder.Entity<WspUser>()
                .HasIndex(w => w.PhoneNumber)
                .IsUnique();

        }

    }
}
