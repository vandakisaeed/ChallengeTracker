using Microsoft.EntityFrameworkCore;
using ChallengTracker.Models;

namespace ChallengTracker.Infrastructure
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<Challenge> Challenges => Set<Challenge>();
        public DbSet<Membership> Memberships => Set<Membership>();
        public DbSet<ProgressEntry> ProgressEntries => Set<ProgressEntry>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(b =>
            {
                b.HasKey(u => u.Id);
                b.HasIndex(u => u.Email).IsUnique();
                b.Property(u => u.DisplayName).IsRequired();
                b.Property(u => u.Email).IsRequired();
                b.Property(u => u.PasswordHash).IsRequired();
            });

            modelBuilder.Entity<Challenge>(b =>
            {
                b.HasKey(c => c.Id);
                b.Property(c => c.Title).IsRequired();
                b.HasOne(c => c.Owner).WithMany().HasForeignKey(c => c.OwnerId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Membership>(b =>
            {
                b.HasKey(m => m.Id);
                b.HasOne(m => m.User).WithMany(u => u.Memberships).HasForeignKey(m => m.UserId);
                b.HasOne(m => m.Challenge).WithMany(c => c.Memberships).HasForeignKey(m => m.ChallengeId);
            });

            modelBuilder.Entity<ProgressEntry>(b =>
            {
                b.HasKey(p => p.Id);
                b.HasOne(p => p.User).WithMany(u => u.ProgressEntries).HasForeignKey(p => p.UserId);
                b.HasOne(p => p.Challenge).WithMany(c => c.ProgressEntries).HasForeignKey(p => p.ChallengeId);
                b.Property(p => p.Amount).HasColumnType("decimal(18,2)");
            });
        }
    }
}
