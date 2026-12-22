using Microsoft.AspNetCore.Mvc;
using TicketsMVC.Data;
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

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create()
        {
            return View();
        }

    }
}

       