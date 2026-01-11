using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using proiect_medii_bun.Data;

namespace proiect_medii_bun.Seed
{
    public static class IdentitySeed
    {
        public static async Task SeedRolesAndAdminAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();
            var db = serviceProvider.GetRequiredService<ApplicationDbContext>();

            // =======================
            // ROLES
            // =======================
            string[] roles = { "Admin", "Mechanic", "Client" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // =======================
            // ADMIN
            // =======================
            string adminEmail = "admin@serviceauto.ro";
            string adminPassword = "Admin123!";

            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                adminUser = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, adminPassword);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            // =======================
            // MECHANICS (MULTIPLE)
            // =======================
            var mechanicAccounts = new[]
            {
                new { Email = "mecanic1@test.ro", Password = "Aa123!", FullNameInDb = "NUME MECANIC 1" },
                new { Email = "mecanic2@test.ro", Password = "Bb123!", FullNameInDb = "NUME MECANIC 2" },
                new { Email = "mecanic3@test.ro", Password = "Cc123!", FullNameInDb = "NUME MECANIC 3" }
            };

            foreach (var acc in mechanicAccounts)
            {
                var mechUser = await userManager.FindByEmailAsync(acc.Email);

                if (mechUser == null)
                {
                    mechUser = new IdentityUser
                    {
                        UserName = acc.Email,
                        Email = acc.Email,
                        EmailConfirmed = true
                    };

                    await userManager.CreateAsync(mechUser, acc.Password);
                }

                if (!await userManager.IsInRoleAsync(mechUser, "Mechanic"))
                {
                    await userManager.AddToRoleAsync(mechUser, "Mechanic");
                }

                // Link Identity user -> Mechanic entity
                var mechanicEntity = await db.Mechanics
                    .FirstOrDefaultAsync(m => m.FullName == acc.FullNameInDb);

                if (mechanicEntity != null)
                {
                    mechanicEntity.UserId = mechUser.Id;
                }
            }

            await db.SaveChangesAsync();
        }
    }
}
