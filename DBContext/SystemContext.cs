using ChatBoti8aAPI.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace ChatBoti8aAPI.DBContext
{
    public class SystemContext:DbContext
    {
        public SystemContext(DbContextOptions<SystemContext> options) : base(options){}
        public DbSet<User> Users { get; set; }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<SuperAdmin> SuperAdmins { get; set; }
        public DbSet<WspUser> WspUsers { get; set; }
        public DbSet<Enterprise> Enterprises { get; set; }
        public DbSet<FileRecord> FileRecords { get; set; }
        public DbSet<GoogleUserToken> GoogleUserTokens { get; set; }
        public DbSet<GoogleDriveFolder> GoogleDriveFolders { get; set; }
        public DbSet<Property> Properties { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<NotificationRecipient> NotificationRecipients { get; set; }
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
            modelBuilder.Entity<Enterprise>()
                .HasMany(e => e.Files)
                .WithOne(f => f.Enterprise)
                .HasForeignKey(f => f.EnterpriseId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<GoogleUserToken>()
                .HasOne(g => g.Enterprise)
                .WithOne(e=> e.GoogleUserToken)
                .HasForeignKey<GoogleUserToken>(g => g.EnterpriseID)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<GoogleDriveFolder>()
                .HasOne(g => g.Enterprise)
                .WithOne(e => e.GoogleDriveFolder)
                .HasForeignKey<GoogleDriveFolder>(g => g.EnterpriseID)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<FileRecord>()
                .HasOne(f => f.WspUser)
                .WithMany(u => u.FileRecords)
                .HasForeignKey(f => f.PhoneNumber)
                .HasPrincipalKey(u => u.PhoneNumber)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Property>()
                .HasOne(p => p.WspUser)
                .WithMany(u => u.Properties)
                .HasForeignKey(p => p.WspUserId)
                .OnDelete(DeleteBehavior.SetNull);
            modelBuilder.Entity<Property>()
                .HasOne(p => p.Enterprise)
                .WithMany(e => e.Properties)
                .HasForeignKey(p => p.EnterpriseId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Notification>()
                .HasMany(n => n.Recipients)
                .WithOne(r => r.Notification)
                .HasForeignKey(r => r.NotificationId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<NotificationRecipient>()
                .HasOne(r => r.WspUser)
                .WithMany()
                .HasForeignKey(r => r.WspUserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Unique constraints
            modelBuilder.Entity<Enterprise>()
                .HasIndex(e => e.TaxIdentifier)
                .IsUnique();
            modelBuilder.Entity<WspUser>()
                .HasIndex(w => w.PhoneNumber)
                .IsUnique();
            modelBuilder.Entity<FileRecord>()
                .HasIndex(f => new { f.FileName, f.EnterpriseId })
                .IsUnique();
            modelBuilder.Entity<Notification>()
                .Property(n => n.DayOfMonth)
                .IsRequired();

            modelBuilder.Entity<Notification>()
                .HasCheckConstraint(
                    "CK_Notification_DayOfMonth",
                    "[DayOfMonth] >= 1 AND [DayOfMonth] <= 28"
                );
        }

    }
}
