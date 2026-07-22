using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LegacyBarber.Dominio.Models
{
    public class Pago
    {
        public int Id { get; set; }

        [Required]
        public int CitaId { get; set; }
        public Cita? Cita { get; set; }

        [Required, StringLength(20)]
        public string Metodo { get; set; } = "Efectivo"; // Yape o Efectivo

        [Required]
        [Column(TypeName = "decimal(10, 2)")]
        public decimal Monto { get; set; }

        public DateTime FechaPago { get; set; } = DateTime.UtcNow;

        [StringLength(300)]
        public string? Observacion { get; set; }
    }
}
