using GestaoEscolarModelo.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace GestaoEscolarContext.DataLayer.Configuration
{
    public class ConfigureIdentity
    {
        // Criar metodo Task para criar os utizadores
        // O IServiceProvider, permite obter o UserManager e o RoleManager para a aplicação funcionar com o users e roles.
        public static async Task CriarUtilizadorAdminAsync(IServiceProvider provider)
        {
            var roleManager = provider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = provider.GetRequiredService<UserManager<User>>();

            // permite criar os diferentes utilizadores
            var users = new List<(string username, string password, string roleName)>
            {
                ("admin", "Admin", "Admin"),
                ("professor", "Professor", "Professor")
            };

            foreach (var role in users)
            {
                await SeedUsersAndRoles(roleManager, userManager, role.username, role.password, role.roleName);
            }
        }

        // metedo auxiliar que permite criar tantos as roles como os utilizadores
        private static async Task SeedUsersAndRoles(RoleManager<IdentityRole> roleManager, UserManager<User> userManager, string username, string password, string roleName)
        {
            if (await roleManager.FindByNameAsync(roleName) == null)
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }

            if (await userManager.FindByNameAsync(username) == null)
            {
                User user = new User { UserName = username };
                var result = await userManager.CreateAsync(user, password);

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, roleName);
                }

            }
        }
    }
}