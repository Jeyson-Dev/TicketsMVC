namespace TicketsMVC.Models
{
    // DATOS QUE NECESITA LA PAGINA DEL LISTADO: UNA PAGINA DE TICKETS + FILTROS + CONTADORES
    public class ListadoTickets
    {
        public List<Ticket> Tickets { get; set; } = new();

        // FILTROS ACTIVOS (null = SIN FILTRO)
        public string? Estado { get; set; }
        public string? Buscar { get; set; }

        // CONTADORES (TIENEN EN CUENTA LA BUSQUEDA, PERO NO EL FILTRO DE ESTADO)
        public int Total { get; set; }
        public int Abiertos { get; set; }
        public int EnProgreso { get; set; }
        public int Cerrados { get; set; }

        // PAGINACION
        public int Resultados { get; set; }
        public int Pagina { get; set; } = 1;
        public int TotalPaginas { get; set; } = 1;

        public bool HayFiltros => Estado != null || Buscar != null;
    }
}
