using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LegacyBarber.Dominio.Models
{
    public class Cita
    {
        public int Id { get; set; }

        [Required, StringLength(10)]
        public string Codigo { get; set; } = string.Empty; // Formato C######

        [Required]
        public int BarberoId { get; set; }
        public Barbero? Barbero { get; set; }

        [Required]
        public int ServicioId { get; set; }
        public Servicio? Servicio { get; set; }

        [Required, StringLength(100)]
        public string NombreCliente { get; set; } = string.Empty;

        [Required, RegularExpression(@"^\d{9}$")] // INV-03: Tel�fono celular de 9 d�gitos exactos
        public string Telefono { get; set; } = string.Empty;

        [EmailAddress, StringLength(200)]
        public string? Email { get; set; }

        [Required]
        public DateTime Fecha { get; set; }

        [Required]
        public TimeSpan HoraInicio { get; set; }

        [Required]
        public TimeSpan HoraFin { get; set; }

        [Required, StringLength(20)]
        public string Estado { get; set; } = "pendiente"; // pendiente, confirmada, completada, cancelada

        [Required]
        [Column(TypeName = "decimal(10, 2)")]
        public decimal Precio { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.Now;
        public DateTime? FechaModifica { get; set; }

        // Relaciones 1:1
        public Pago? Pago { get; set; }
        public Resenia? Resenia { get; set; }
        // Relación con el Cliente Autenticado (Opcional para mantener compatibilidad)
        public int? ClienteId { get; set; }
    }
}
