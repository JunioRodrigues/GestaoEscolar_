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

            // variavies para armazenar os dados de username, password e role
            string userName = "admin";
            string password = "Admin";
            string roleName = "Admin";

            // Caso não exista nenhma entidade ele cria
            if (await roleManager.FindByNameAsync(roleName) == null)
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }

            // Caso não exista username ele cria e adiciona a role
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