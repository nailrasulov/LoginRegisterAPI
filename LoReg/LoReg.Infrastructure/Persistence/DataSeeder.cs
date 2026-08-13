using LoReg.Application.Common;
using LoReg.Domain.Enums;
using LoReg.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoReg.Infrastructure.Persistence
{
    public static class DataSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();

            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<int>>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();

            await SeedRolesAsync(roleManager);
            await SeedUsersAsync(userManager);
        }

        private static async Task SeedRolesAsync(RoleManager<IdentityRole<int>> roleManager)
        {
            var roles = new[] { Roles.Patient, Roles.Doctor, Roles.Admin};

            foreach (var role in roles)
            {
                var exists = await roleManager.RoleExistsAsync(role);
                if(!exists)
                {
                    await roleManager.CreateAsync(new IdentityRole<int>(role));
                }
            }
        }

        private static async Task SeedUsersAsync(UserManager<AppUser> userManager)
        {
            const string adminUsername = "admin";
            const string adminPassword = "Admin@123";

            var existingAdmin = await userManager.FindByNameAsync(adminUsername);  
            if(existingAdmin is not null)
            {
                return;
            }

            var admin = new AppUser
            {
                UserName = adminUsername,
                FullName = "System Administrator",
                DateOfBirth = DateTime.SpecifyKind(new DateTime(2005, 09, 19), DateTimeKind.Utc),
                Gender = Gender.Kişi,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            var result = await userManager.CreateAsync(admin, adminPassword);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(admin, Roles.Admin);
            }
            else
            {
                throw new InvalidOperationException(
                $"Admin seed zamanı xəta baş verdi: {string.Join("; ", result.Errors.Select(e => e.Description))}");
            }
        }

    }
}
