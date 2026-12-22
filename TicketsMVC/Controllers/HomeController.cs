using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Security.Claims;
using TicketsMVC.Models;
using TicketsMVC.Services;

namespace TicketsMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly TicketsService _service;

        // SE INYECTA EL SERVICIO PARA MOSTRAR LOS TICKETS RECIENTES EN EL INICIO
        public HomeController(TicketsService service)
        {
            _service = service;
        }

        // INICIO
        // - Sin sesion: la vista muestra la bienvenida y los botones de acceso (no necesita datos).
        // - Con sesion: se envian los tickets (todos si es Admin, solo los suyos si es User)
        //   y la vista muestra un resumen y los 5 mas recientes.
        public async Task<IActionResult> Index()
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return View(new List<Ticket>());
            }

            List<Ticket> tickets;
            if (User.IsInRole("Admin"))
            {
                tickets = await _service.ObtenerTicketsAsync();
            }
            else
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
                tickets = await _service.ObtenerTicketsPorUsuarioAsync(userId);
            }

            return View(tickets);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
