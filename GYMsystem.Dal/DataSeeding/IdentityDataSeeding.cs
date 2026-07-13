using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GYMsystem.Dal.Models;
using GYMsystem.DbContext;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace GYMsystem.Dal.DataSeeding
{
    public static class IdentityDataSeeding
    {
        public static async Task IdentityDataSeedingAsync(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager,ILogger logger ,CancellationToken ct = default)
        {
            try
            {
                var hasuser = await userManager.Users.AnyAsync();
                var hasRoles = await roleManager.Roles.AnyAsync();

                if (hasuser && hasRoles) return;
                if (!hasRoles)
                {
                    var roles = new List<IdentityRole>()
                {
                    new IdentityRole("SuperAdmin"),
                    new IdentityRole("Admin")
                };

                    foreach (var role in roles)
                    {
                        if (!await roleManager.RoleExistsAsync(role.Name))
                        {
                            await roleManager.CreateAsync(role);

                        }
                    }
                }
                if (!hasuser)
                {
                    var superAdmin = new ApplicationUser()
                    {
                        FirstName = "Mohamed",
                        LastName = "Taha",
                        UserName = "MohamedTaha",
                        Email = "Mt21102002@gmail.com",
                        PhoneNumber = "1234567890",
                    };
                    await userManager.CreateAsync(superAdmin, "mt21102002@#");

                    await userManager.AddToRoleAsync(superAdmin, "SuperAdmin");

                    var admin = new ApplicationUser()
                    {
                        FirstName = "mohamed",
                        LastName = "gamal",
                        UserName = "Mohamedgamal",
                        Email = "Mohamedgama@gmail.com",
                        PhoneNumber = "1234567899",
                    };
                    await userManager.CreateAsync(admin, "mg21102002@#");
                    await userManager.AddToRoleAsync(admin, "Admin");
                }



            }
            catch (Exception ex)
            {
                logger.LogError(ex.Message);
                return;
            }
        }
    }
}
