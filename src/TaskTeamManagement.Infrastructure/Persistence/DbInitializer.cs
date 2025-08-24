using Microsoft.EntityFrameworkCore;
using TaskTeamManagement.Application.Common.Interfaces;
using TaskTeamManagement.Domain.Entities;
using TaskTeamManagement.Domain.Enums;


namespace TaskTeamManagement.Infrastructure.Persistence
{
    public static class DbInitializer
    {
        public static void MigrateAndSeed(IAppDbContext db, IPasswordHasher hasher)
        {
            db.Database.Migrate();

            if (!db.Users.Any())
            {
                var admin = new User { FullName = "Admin", Email = "admin@demo.com", Role = Role.Admin, PasswordHash = hasher.Hash("Admin123!") };
                var manager = new User { FullName = "Manager", Email = "manager@demo.com", Role = Role.Manager, PasswordHash = hasher.Hash("Manager123!") };
                var employee = new User { FullName = "Employee", Email = "employee@demo.com", Role = Role.Employee, PasswordHash = hasher.Hash("Employee123!") };

                db.Users.AddRange(admin, manager, employee);
                db.SaveChangesAsync();

                var team = new Team { Name = "Default Team", Description = "Seeded team" };
                db.Teams.Add(team);
                db.SaveChangesAsync();
            }
        }
    }
}
