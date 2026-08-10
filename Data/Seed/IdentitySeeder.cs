using Microsoft.AspNetCore.Identity;

namespace IKTOHA.Web.Data.Seed
{
    public static class IdentitySeeder
    {
        public static async Task SeedAsync(
            IServiceProvider services)
        {
            var roleManager =
                services.GetRequiredService<RoleManager<IdentityRole>>();

            var userManager =
    services.GetRequiredService<UserManager<ApplicationUser>>();

            // ==========================
            // ROLES
            // ==========================

            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(
                    new IdentityRole("Admin"));
            }

            if (!await roleManager.RoleExistsAsync("Customer"))
            {
                await roleManager.CreateAsync(
                    new IdentityRole("Customer"));
            }

            // ==========================
            // ADMIN USER
            // ==========================

            string adminEmail = "admin@iktoha.com";

            var adminUser =
                await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                await userManager.CreateAsync(
                    adminUser,
                    "Ikram@Mortoza@Hadi@2026");
            }

            if (!await userManager.IsInRoleAsync(
                    adminUser,
                    "Admin"))
            {
                await userManager.AddToRoleAsync(
                    adminUser,
                    "Admin");
            }
        }
    }
}