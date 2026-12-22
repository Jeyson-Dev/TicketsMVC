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

        // GUARDA UN NUEVO TICKET EN LA BASE DE DATOS
        public async Task CrearTicketAsync(Ticket ticket)
        {
            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();
        }

        // ACTUALIZA UN TICKET EXISTENTE (DEVUELVE false SI NO EXISTE)
        // Solo se copian los campos editables: UsuarioId y FechaCreacion no cambian
        public async Task<bool> EditarTicketAsync(Ticket ticket)
        {
            var existente = await _context.Tickets.FindAsync(ticket.Id);
            if (existente == null)
            {
                return false;
            }

            existente.Titulo = ticket.Titulo;
            existente.Descripcion = ticket.Descripcion;
            existente.Prioridad = ticket.Prioridad;
            existente.Estado = ticket.Estado;
            await _context.SaveChangesAsync();
            return true;
        }

        // ELIMINA UN TICKET SI EXISTE
        public async Task EliminarTicketAsync(int id)
        {
            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket != null)
            {
                _context.Tickets.Remove(ticket);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Ticket>> ObtenerTicketsPorUsuarioAsync(string userId) => await _context.Tickets.Where(t => t.UsuarioId == userId).ToListAsync();
    }
}
