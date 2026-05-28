using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CapponeSistema.Dominio.Models
{
    public class Servicio
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required, StringLength(300)]
        public string Descripcion { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(10, 2)")] // Mapeo exacto para SQL Server
        public decimal Precio { get; set; }

        [Required]
        public int DuracionMin { get; set; }

        [Required, StringLength(10)]
        public string Emoji { get; set; } = "✂️";

        public bool Activo { get; set; } = true;
    }
}