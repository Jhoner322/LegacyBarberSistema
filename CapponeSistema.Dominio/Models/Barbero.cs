using System.ComponentModel.DataAnnotations;

namespace CapponeSistema.Dominio.Models
{
    public class Barbero
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required, StringLength(150)]
        public string Especialidad { get; set; } = string.Empty;

        [Required, StringLength(10)]
        public string Avatar { get; set; } = "✂️";

        public bool Activo { get; set; } = true;
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        // Relaciones de navegación
        public ICollection<HorarioBarbero> Horarios { get; set; } = new List<HorarioBarbero>();
        public ICollection<Cita> Citas { get; set; } = new List<Cita>();
    }
}