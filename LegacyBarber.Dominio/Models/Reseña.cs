using System.ComponentModel.DataAnnotations;

namespace LegacyBarber.Dominio.Models
{
    public class Reseña
    {
        public int Id { get; set; }

        [Required]
        public int CitaId { get; set; }
        public Cita? Cita { get; set; }

        [Required]
        public int BarberoId { get; set; }
        public Barbero? Barbero { get; set; }

        [Required]
        [Range(1, 5)] // INV-14: Calificación entre 1 y 5 estrellas
        public byte Calificacion { get; set; }

        [StringLength(500)]
        public string? Comentario { get; set; }

        public DateTime FechaReseña { get; set; } = DateTime.UtcNow;
    }
}
