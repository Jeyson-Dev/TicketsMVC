using Microsoft.EntityFrameworkCore;
using TicketsMVC.Models;

namespace TicketsMVC.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Ticket> Tickets { get; set; }
    }
}
