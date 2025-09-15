using HunterGym.DAL.DB;
using HunterGym.DAL.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HunterGym.Seed
{
    public static class DataSeeder
    {
        public static async Task SeedAsync(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            ApplicationDBcontext dbContext,
            ILogger logger = null)
        {
            // 1) Ensure DB migrations applied (optional, but useful in dev)
            try
            {
                await dbContext.Database.MigrateAsync();
            }
            catch (Exception ex)
            {
                logger?.LogWarning(ex, "Could not apply migrations (you may handle migrations elsewhere).");
            }

            // 2) Roles to ensure exist
            var roles = new[] { "Owner,Worker" };

            foreach (var r in roles)
            {
                if (!await roleManager.RoleExistsAsync(r))
                {
                    var roleResult = await roleManager.CreateAsync(new IdentityRole(r));
                    if (!roleResult.Succeeded)
                    {
                        var errors = string.Join("; ", roleResult.Errors.Select(e => e.Description));
                        logger?.LogError("Failed creating role {Role}: {Errors}", r, errors);
                    }
                }
            }

            // 3) Users to seed (modify emails/usernames/passwords as needed)
            var users = new[]
            {
                new {UserName = "MohammedMousa",       Email = "MohammedMousa@yourapp.com",       Phone = "01159501897", Role = "Owner",        Password = "AaZz@123"},
                new {UserName = "Abdelrazek",       Email = "Abdelrazek@yourapp.com",       Phone = "01000000002", Role = "Owner",        Password = "AaZz@123"},
                new {UserName = "AhmedHassan",  Email = "AhmedHassan@yourapp.com",       Phone = "01000000003", Role = "Owner",   Password = "AaZz@123"},
                new {UserName = "MohammedHassan",  Email = "MohammedHassan@yourapp.com",         Phone = "01000000004", Role = "Owner",Password = "AaZz@123"},
                new {UserName = "AhmedSaad", Email = "AhmedSaad@yourapp.com",       Phone = "01551934804", Role = "Worker",  Password = "AaZz@123"}
            };

            foreach (var u in users)
            {
                try
                {
                    var existing = await userManager.FindByEmailAsync(u.Email);
                    if (existing != null)
                    {
                        logger?.LogInformation("User {Email} already exists — skipping.", u.Email);
                        continue;
                    }

                    var user = new ApplicationUser
                    {
                        UserName = u.UserName,
                        Email = u.Email,
                        EmailConfirmed = true,
                        PhoneNumber = u.Phone
                    };

                    var createResult = await userManager.CreateAsync(user, u.Password);
                    if (!createResult.Succeeded)
                    {
                        var errs = string.Join("; ", createResult.Errors.Select(e => e.Description));
                        logger?.LogError("Failed to create user {Email}: {Errors}", u.Email, errs);
                        Console.WriteLine($"❌ Failed to create {u.Email}: {errs}");
                        continue; // move to next user
                    }

                    if (!string.IsNullOrEmpty(u.Role))
                    {
                        var addRoleResult = await userManager.AddToRoleAsync(user, u.Role);
                        if (!addRoleResult.Succeeded)
                        {
                            var errs = string.Join("; ", addRoleResult.Errors.Select(e => e.Description));
                            logger?.LogError("Failed adding role {Role} to {Email}: {Errors}", u.Role, u.Email, errs);
                            Console.WriteLine($"❌ Failed role {u.Role} for {u.Email}: {errs}");
                        }
                    }

                    if (u.Role == "Owner")
                    {
                        var ownerEntity = new Owner
                        {
                            ApplicationUserId = user.Id
                        };
                        dbContext.owners.Add(ownerEntity);
                        await dbContext.SaveChangesAsync();
                    }

                    logger?.LogInformation("✅ Seeded user {Email} with role {Role}.", u.Email, u.Role);
                    Console.WriteLine($"✅ Seeded {u.Email} with role {u.Role}");
                }
                catch (Exception ex)
                {
                    logger?.LogError(ex, "Unexpected error seeding user {Email}", u.Email);
                    Console.WriteLine($"💥 Error for {u.Email}: {ex.Message}");
                }
            }

        }
    }
}
