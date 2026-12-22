using Microsoft.AspNetCore.Mvc;
using TicketsMVC.Models;
using TicketsMVC.Services;

namespace TicketsMVC.Controllers
{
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
            // TRAEMOS LA LISTA DE TICKETS
            var tickets = await _service.ObtenerTicketsAsync();
            // PASAMOS LA LISTA AL VIEW
            return View(tickets);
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

            await _service.CrearTicketAsync(ticket);
            return RedirectToAction(nameof(Index));
        }

    }
}

       