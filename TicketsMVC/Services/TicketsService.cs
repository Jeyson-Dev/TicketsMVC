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
    }
}
