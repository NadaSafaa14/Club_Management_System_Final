using System.Diagnostics;
using Club_System.Models;
using Microsoft.EntityFrameworkCore;

namespace Club_System.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<ClubActivity> ClubActivities { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Registration> Registrations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ClubActivity>()
                .HasMany(x => x.Registrations)
                .WithOne(x => x.Activity)
                .HasForeignKey(x => x.ActivityId);

            modelBuilder.Entity<Member>()
                .HasMany(x => x.Registrations)
                .WithOne(x => x.Member)
                .HasForeignKey(x => x.MemberId);
        }
    }
}
