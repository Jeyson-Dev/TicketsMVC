using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace TicketsMVC.Data
{
    public class DbInicializador
    {
        public static void Inicializar(IServiceProvider serviceProvider)
        {
            // SERVICIO PARA GESTIONAR ROLES
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

            // DEFINIMOS LOS NOMBRES DE LOS ROLES
            string[] roleNames = { "Admin", "User" };

            foreach (var roleName in roleNames)
            {
                // Verificamos si el rol existe para no duplicarlo
                if (!roleManager.RoleExistsAsync(roleName).Result)
                {
                    // Creamos el rol dentro de la base de datos
                    roleManager.CreateAsync(new IdentityRole(roleName)).Wait();
                }
            }

            // Crear usuario de prueba (ADMIN)
            string emailAdmin = "admin@example.com";
            string passwordAdmin = "Password123!";

            // Verificamos si el usuario ya existe
            var admin = userManager.FindByEmailAsync(emailAdmin).Result;
            if (admin == null)
            {
                // Creamos el usuario
                admin = new IdentityUser
                {
                    UserName = emailAdmin,
                    Email = emailAdmin
                };
                var resultadoAdmin = userManager.CreateAsync(admin, passwordAdmin).Result;
                // Asignamos el rol de Admin solo si el usuario se creo bien
                if (resultadoAdmin.Succeeded)
                {
                    userManager.AddToRoleAsync(admin, "Admin").Wait();
                }
            }

            // Crear usuario de prueba (USER)
            string emailUser = "user@example.com";
            string passwordUser = "Password123!";

            // Verificamos si el usuario ya existe
            var usuario = userManager.FindByEmailAsync(emailUser).Result;
            if (usuario == null)
            {
                // Creamos el usuario
                usuario = new IdentityUser
                {
                    UserName = emailUser,
                    Email = emailUser
                };
                var resultadoUsuario = userManager.CreateAsync(usuario, passwordUser).Result;
                // Asignamos el rol de User solo si el usuario se creo bien
                if (resultadoUsuario.Succeeded)
                {
                    userManager.AddToRoleAsync(usuario, "User").Wait();
                }
            }
        }
    }
}
