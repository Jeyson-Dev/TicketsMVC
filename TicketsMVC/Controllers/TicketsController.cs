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
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // Si es Admin ve todos, si es User solo puede ver los suyos
            if(User.IsInRole("Admin"))
            {
                // TRAEMOS LA LISTA DE TICKETS
                var tickets = await _service.ObtenerTicketsAsync();
                // PASAMOS LA LISTA AL VIEW
                return View(tickets);
            }
            else
            {
                // TRAEMOS LA LISTA DE TICKETS DEL USUARIO ACTUAL
                var userTickets = await _service.ObtenerTicketsPorUsuarioAsync(userId);
                // PASAMOS LA LISTA AL VIEW
                return View(userTickets);
            }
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

       