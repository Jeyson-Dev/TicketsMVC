using TicketsMVC.Data;
using TicketsMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace TicketsMVC.Services
{
    public class TicketsService
    {
        private readonly ApplicationDbContext _context;

        public TicketsService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Ticket>> ObtenerTicketsAsync() => await _context.Tickets.ToListAsync();
        public async Task<Ticket?> ObtenerTicketPorIdAsync(int id) => await _context.Tickets.FindAsync(id);

        // VALORES PERMITIDOS (LOS USAN LOS FORMULARIOS Y LA VALIDACION)
        public static readonly string[] Estados = { "Abierto", "En Progreso", "Cerrado" };
        public static readonly string[] Prioridades = { "Baja", "Media", "Alta" };

        // CUANTOS TICKETS SE MUESTRAN POR PAGINA
        private const int TicketsPorPagina = 25;

        // TRAE UNA PAGINA DEL LISTADO, CON FILTRO POR ESTADO Y BUSQUEDA
        // userId = null: todos los tickets (Admin) | con valor: solo los de ese usuario
        public async Task<ListadoTickets> ObtenerListadoAsync(string? userId, string? estado, string? buscar, int pagina)
        {
            // UN ESTADO DESCONOCIDO EN LA URL SE IGNORA
            if (!Estados.Contains(estado))
            {
                estado = null;
            }
            buscar = string.IsNullOrWhiteSpace(buscar) ? null : buscar.Trim();

            IQueryable<Ticket> consulta = _context.Tickets.AsNoTracking();
            if (userId != null)
            {
                consulta = consulta.Where(t => t.UsuarioId == userId);
            }

            // BUSCA EN EL TITULO; SI ES UN NUMERO ("5" O "#0005"), TAMBIEN POR ID
            if (buscar != null)
            {
                bool esNumero = int.TryParse(buscar.TrimStart('#'), out int id);
                consulta = consulta.Where(t => t.Titulo.Contains(buscar) || (esNumero && t.Id == id));
            }

            // CONTADORES: UNA SOLA CONSULTA AGRUPADA POR ESTADO
            var conteos = await consulta
                .GroupBy(t => t.Estado)
                .Select(g => new { Estado = g.Key, Cantidad = g.Count() })
                .ToDictionaryAsync(c => c.Estado, c => c.Cantidad);

            int total = conteos.Values.Sum();
            int resultados = estado == null ? total : conteos.GetValueOrDefault(estado);

            if (estado != null)
            {
                consulta = consulta.Where(t => t.Estado == estado);
            }

            // SI PIDEN UNA PAGINA QUE NO EXISTE, SE USA LA MAS CERCANA
            int totalPaginas = Math.Max(1, (int)Math.Ceiling(resultados / (double)TicketsPorPagina));
            pagina = Math.Clamp(pagina, 1, totalPaginas);

            // ORDEN
            // - User, o filtro "Cerrado": los mas recientes primero
            // - Admin: abiertos, luego prioridad mas alta, luego los que llevan mas tiempo esperando
            // El Id al final desempata para que ningun ticket se repita entre paginas
            var ordenada = userId != null || estado == "Cerrado"
                ? consulta.OrderByDescending(t => t.FechaCreacion).ThenByDescending(t => t.Id)
                : consulta
                    .OrderBy(t => t.Estado == "Abierto" ? 0 : t.Estado == "En Progreso" ? 1 : 2)
                    .ThenBy(t => t.Prioridad == "Alta" ? 0 : t.Prioridad == "Media" ? 1 : 2)
                    .ThenBy(t => t.FechaCreacion)
                    .ThenBy(t => t.Id);

            return new ListadoTickets
            {
                Tickets = await ordenada
                    .Skip((pagina - 1) * TicketsPorPagina)
                    .Take(TicketsPorPagina)
                    .ToListAsync(),
                Estado = estado,
                Buscar = buscar,
                Total = total,
                Abiertos = conteos.GetValueOrDefault("Abierto"),
                EnProgreso = conteos.GetValueOrDefault("En Progreso"),
                Cerrados = conteos.GetValueOrDefault("Cerrado"),
                Resultados = resultados,
                Pagina = pagina,
                TotalPaginas = totalPaginas
            };
        }

        // GUARDA UN NUEVO TICKET EN LA BASE DE DATOS
        public async Task CrearTicketAsync(Ticket ticket)
        {
            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();
        }

        // CAMBIA EL ESTADO Y LA PRIORIDAD DE UN TICKET (DEVUELVE false SI NO EXISTE)
        // El titulo y la descripcion no se tocan: son lo que escribio el usuario
        public async Task<bool> EditarTicketAsync(int id, string estado, string prioridad)
        {
            var existente = await _context.Tickets.FindAsync(id);
            if (existente == null)
            {
                return false;
            }

            existente.Estado = estado;
            existente.Prioridad = prioridad;
            await _context.SaveChangesAsync();
            return true;
        }

        // ELIMINA UN TICKET (DEVUELVE false SI YA NO EXISTIA)
        public async Task<bool> EliminarTicketAsync(int id)
        {
            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null)
            {
                return false;
            }

            _context.Tickets.Remove(ticket);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Ticket>> ObtenerTicketsPorUsuarioAsync(string userId) => await _context.Tickets.Where(t => t.UsuarioId == userId).ToListAsync();
    }
}
