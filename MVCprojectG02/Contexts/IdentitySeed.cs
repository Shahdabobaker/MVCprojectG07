using Microsoft.AspNetCore.Identity;
using MVCprojectG02.Entities;

namespace MVCprojectG02.Contexts;

public static class IdentitySeed
{
    public static async Task SeedAsync(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        foreach (var role in new[] { "SuperAdmin", "Admin" })
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        if (await userManager.FindByEmailAsync("Admin@gym.com") is null)
        {
            var admin = new ApplicationUser
            {
                UserName = "GymAdmin",
                Email = "Admin@gym.com",
                PhoneNumber = "01000000000",
                FirstName = "Gym",
                LastName = "Admin",
                EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(admin, "P@ssw0rd");
            if (result.Succeeded)
                await userManager.AddToRoleAsync(admin, "SuperAdmin");
        }

        if (await userManager.FindByEmailAsync("desk@gym.com") is null)
        {
            var desk = new ApplicationUser
            {
                UserName = "FrontDesk",
                Email = "desk@gym.com",
                PhoneNumber = "01100000000",
                FirstName = "Front",
                LastName = "Desk",
                EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(desk, "P@ssw0rd");
            if (result.Succeeded)
                await userManager.AddToRoleAsync(desk, "Admin");
        }
    }
}