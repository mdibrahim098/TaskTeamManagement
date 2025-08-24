using Microsoft.EntityFrameworkCore;
using TaskTeamManagement.Application.Common.Interfaces;
using TaskTeamManagement.Domain.Entities;

namespace TaskTeamManagement.Infrastructure.Persistence
{
    public class AppDbContext : DbContext, IAppDbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Team> Teams => Set<Team>();
        public DbSet<TaskItem> Tasks => Set<TaskItem>();
        public DbSet<Notification> Notifications => Set<Notification>();

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await base.SaveChangesAsync(cancellationToken);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(e =>
            {
                e.HasIndex(x => x.Email).IsUnique();
                e.Property(x => x.FullName).HasMaxLength(200).IsRequired();
                e.Property(x => x.Email).HasMaxLength(200).IsRequired();
            });

            modelBuilder.Entity<Team>(e =>
            {
                e.Property(x => x.Name).HasMaxLength(200).IsRequired();
            });

            modelBuilder.Entity<TaskItem>(e =>
            {
                e.Property(x => x.Title).HasMaxLength(200).IsRequired();
                e.HasOne(x => x.AssignedToUser)
                  .WithMany(x => x.AssignedTasks)
                  .HasForeignKey(x => x.AssignedToUserId)
                  .OnDelete(DeleteBehavior.SetNull);

                e.HasOne(x => x.CreatedByUser)
                  .WithMany(x => x.CreatedTasks)
                  .HasForeignKey(x => x.CreatedByUserId)
                  .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.Team)
                  .WithMany()
                  .HasForeignKey(x => x.TeamId)
                  .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
