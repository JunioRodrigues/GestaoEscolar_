using GestaoEscolarModelo.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace GestaoEscolarContext.DataLayer.Configuration
{
    public class ConfigureIdentity
    {
        public static async Task CriarUtilizadorAdminAsync(IServiceProvider provider)
        {
            var roleManager = provider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = provider.GetRequiredService<UserManager<User>>();

            string userName = "admin";
            string password = "admin";
            string roleName = "Admin";

            // if role doesn't exist, create it
            if (await roleManager.FindByIdAsync(roleName) == null)
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }

            // if username doesn't exist, create it add a role
            if (await userManager.FindByNameAsync(userName) == null)
            {
                User user = new User { UserName = userName };
                var result = await userManager.CreateAsync(user, password);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, roleName);
                }

            }
        }
    }
}