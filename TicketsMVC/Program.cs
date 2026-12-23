using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TicketsMVC.Data;
using TicketsMVC.Services;

namespace TicketsMVC
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            // Cadena de conexion con la base de datos
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            // Identity para los usuarios
            // Para que haya diferentes niveles y seguridad
            builder.Services.AddDefaultIdentity<IdentityUser>
                (options => 
                { 
                    options.SignIn.RequireConfirmedAccount = false; // Para que no se haga confirmacion por email
                    options.Password.RequireDigit = false; // Regla de contrasenas sencillas
                    options.Password.RequiredLength = 8; // Cantidad de caracteres minimos de la contrasena
                    options.Password.RequireNonAlphanumeric = false; // No pide simbolos
                    options.Password.RequireUppercase = false; // No requiere mayusculas
                })
                .AddRoles<IdentityRole>() // Agrega el sistema de roles a nuestro proyecto
                .AddErrorDescriber<ErroresIdentity>() // Mensajes de error en español
                .AddEntityFrameworkStores<ApplicationDbContext>(); //

            // Habilitar paginas de razor
            builder.Services.AddRazorPages();

            // Agregando el servicio
            builder.Services.AddScoped<TicketsService>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            // -- SIEMPRE EN ESTE ORDEN --
            // Primero se pregunta quien eres y luego que puedes hacer
            app.UseAuthentication(); // Quien eres??
            app.UseAuthorization(); // Que puedes hacer??

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            // Rutas de las paginas Razor de Identity (Login, Register, Logout...)
            app.MapRazorPages()
                .WithStaticAssets();

            using (var scope = app.Services.CreateScope())
            {
                var serviceProvider = scope.ServiceProvider;
                DbInicializador.Inicializar(serviceProvider);
            }

            app.Run();
        }
    }
}
