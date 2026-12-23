using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TicketsMVC.Models;
using TicketsMVC.Services;

namespace TicketsMVC.Controllers
{
    [Authorize] // SOLO USUARIOS AUTENTICADOS VAN A PODER ACCEDER
    // Cuando se coloca a la clase completa todos los metodos quedan protegidos
    // Es decir, solo los usuarios que tengan una cuenta van a poder acceder
    public class TicketsController : Controller
    {
        private readonly TicketsService _service;

        public TicketsController(TicketsService service)
        {
            _service = service;
        }

        // TRAE EL LISTADO DE TICKETS
        // Los filtros llegan por la URL: /Tickets?estado=Abierto&buscar=pantalla&pagina=2
        public async Task<IActionResult> Index(string? estado, string? buscar, int pagina = 1)
        {
            // Si es Admin ve todos (null), si es User solo puede ver los suyos
            string? userId = User.IsInRole("Admin")
                ? null
                : User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";

            var listado = await _service.ObtenerListadoAsync(userId, estado, buscar, pagina);
            return View(listado);
        }

        // MUESTRA EL FORMULARIO VACIO
        public IActionResult Create()
        {
            return View();
        }

        // RECIBE LOS DATOS DEL FORMULARIO Y GUARDA EL TICKET
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Ticket ticket)
        {
            // SI HAY ERRORES DE VALIDACION, VOLVEMOS AL FORMULARIO CON LOS DATOS
            if (!ModelState.IsValid)
            {
                return View(ticket);
            }

            // Obtenemos el ID del usuario que tiene la sesion iniciada
            ticket.UsuarioId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            await _service.CrearTicketAsync(ticket);
            return RedirectToAction(nameof(Index));
        }

        // MUESTRA EL FORMULARIO CON LOS DATOS DEL TICKET
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var ticket = await _service.ObtenerTicketPorIdAsync(id);
            if (ticket == null)
            {
                return NotFound();
            }
            return View(ticket);
        }

        // GUARDA LOS CAMBIOS DEL TICKET
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Ticket ticket)
        {
            if (!ModelState.IsValid)
            {
                return View(ticket);
            }

            // SI EL TICKET YA NO EXISTE, RESPONDEMOS 404
            if (!await _service.EditarTicketAsync(ticket))
            {
                return NotFound();
            }
            return RedirectToAction(nameof(Index));
        }

        // ELIMINA EL TICKET (LLAMADO DESDE EL MODAL)
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.EliminarTicketAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}

       