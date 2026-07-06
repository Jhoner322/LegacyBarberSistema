using System.ComponentModel.DataAnnotations;

namespace CapponeSistema.Aplicacion.Services.Dtos
{
    public class ReseniaDto
    {
        [Required]
        public int CitaId { get; set; }

        [Required]
        [Range(1, 5)]
        public byte Calificacion { get; set; }

        [StringLength(500)]
        public string? Comentario { get; set; }
    }
}
