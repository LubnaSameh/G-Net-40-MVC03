using GymManagementSystem.DAL.Data;
using GymManagementSystem.DAL.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.PL.Data;

public static class DataSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DataSeeder");
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        try
        {
            await context.Database.MigrateAsync();
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Database migration was skipped. Check the SQL Server connection string.");
            return;
        }

        if (!await roleManager.RoleExistsAsync("Admin"))
        {
            await roleManager.CreateAsync(new IdentityRole("Admin"));
        }

        var adminEmail = "admin@gym.com";
        var admin = await userManager.FindByEmailAsync(adminEmail);
        if (admin is null)
        {
            admin = new ApplicationUser
            {
                FirstName = "Gym",
                LastName = "Admin",
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                PhoneNumber = "01000000000"
            };
            await userManager.CreateAsync(admin, "Admin@123");
            await userManager.AddToRoleAsync(admin, "Admin");
        }

        if (!await context.Plans.AnyAsync())
        {
            context.Plans.AddRange(
                new Plan { Name = "Basic Plan", Description = "Gym access and standard training sessions.", DurationDays = 30, Price = 500, IsActive = true },
                new Plan { Name = "Premium Plan", Description = "Gym access, classes, and trainer guidance.", DurationDays = 90, Price = 1300, IsActive = true });
        }

        if (!await context.Trainers.AnyAsync())
        {
            context.Trainers.Add(new Trainer
            {
                Name = "Ahmed Hassan",
                Email = "ahmed.trainer@gym.com",
                Phone = "01012345678",
                DateOfBirth = new DateTime(1990, 5, 10),
                Gender = Gender.Male,
                Specialties = TrainerSpecialty.GeneralFitness,
                Address = new Address { BuildingNumber = "12", Street = "Tahrir", City = "Cairo" }
            });
        }

        if (!await context.Members.AnyAsync())
        {
            context.Members.Add(new Member
            {
                Name = "Mona Ali",
                Email = "mona.member@gym.com",
                Phone = "01112345678",
                DateOfBirth = new DateTime(1998, 3, 4),
                Gender = Gender.Female,
                Address = new Address { BuildingNumber = "22", Street = "Nile", City = "Giza" },
                HealthRecord = new HealthRecord
                {
                    Height = 165,
                    Weight = 62,
                    BloodType = "A+",
                    Note = "No restrictions."
                }
            });
        }

        await context.SaveChangesAsync();

        if (!await context.Sessions.AnyAsync())
        {
            var trainerId = await context.Trainers.Select(x => x.Id).FirstAsync();
            var categoryId = await context.Categories.Select(x => x.Id).FirstAsync();
            context.Sessions.Add(new Session
            {
                Description = "Morning cardio session",
                Capacity = 10,
                StartDate = DateTime.Now.AddDays(3).Date.AddHours(10),
                EndDate = DateTime.Now.AddDays(3).Date.AddHours(11),
                TrainerId = trainerId,
                CategoryId = categoryId
            });
            await context.SaveChangesAsync();
        }
    }
}
