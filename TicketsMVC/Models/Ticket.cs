using System.ComponentModel.DataAnnotations;

namespace TicketsMVC.Models
{
    public class Ticket
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El título es obligatorio")]
        [StringLength(100, ErrorMessage = "El título no puede exceder los 100 caracteres")]
        public string Titulo { get; set; } = string.Empty; // EVITA NULOS

        [Required(ErrorMessage = "La descripción es obligatoria")]
        [StringLength(1000, ErrorMessage = "La descripción no puede exceder los 1000 caracteres")]
        public string Descripcion { get; set; } = string.Empty; // EVITA NULOS

        // FECHA DE CREACION DEL TICKET POR DEFECTO
        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        // ESTADO INICIAL DEL TICKET POR DEFECTO
        [Required(ErrorMessage = "El estado es obligatorio")]
        public string Estado { get; set; } = "Abierto";

        [Required(ErrorMessage = "La prioridad es obligatoria")]
        public string Prioridad { get; set; } = "Baja";

        // ID del usuario de Identity que creo el ticket
        public string UsuarioId { get; set; } = string.Empty;
    }
}
