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

            // TempData GUARDA EL AVISO HASTA LA SIGUIENTE PAGINA (SE MUESTRA EN _Layout)
            TempData["Mensaje"] = $"Ticket #{ticket.Id:D4} creado. Puedes seguir su estado en este listado.";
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

        // GUARDA EL ESTADO Y LA PRIORIDAD (LLAMADO DESDE EL DETALLE Y DESDE LA PAGINA Edit)
        // Solo se reciben esos dos campos: el texto del usuario no se puede cambiar
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, string estado, string prioridad, string? volver)
        {
            // SOLO SE ACEPTAN LOS VALORES DE LAS LISTAS
            if (!TicketsService.Estados.Contains(estado) || !TicketsService.Prioridades.Contains(prioridad))
            {
                return BadRequest();
            }

            // SI EL TICKET YA NO EXISTE, RESPONDEMOS 404
            if (!await _service.EditarTicketAsync(id, estado, prioridad))
            {
                return NotFound();
            }

            TempData["Mensaje"] = $"Ticket #{id:D4} guardado. Estado: {estado}. Prioridad: {prioridad}.";
            return VolverAlListado(volver);
        }

        // ELIMINA EL TICKET (LLAMADO DESDE EL MODAL)
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, string? volver)
        {
            bool eliminado = await _service.EliminarTicketAsync(id);
            TempData["Mensaje"] = eliminado
                ? $"Ticket #{id:D4} eliminado."
                : $"El ticket #{id:D4} ya había sido eliminado.";
            return VolverAlListado(volver);
        }

        // REGRESA AL LISTADO CON LOS MISMOS FILTROS Y PAGINA
        // Url.IsLocalUrl EVITA QUE ALGUIEN USE "volver" PARA REDIRIGIR A OTRO SITIO
        private IActionResult VolverAlListado(string? volver) =>
            Url.IsLocalUrl(volver) ? LocalRedirect(volver) : RedirectToAction(nameof(Index));
    }
}

       