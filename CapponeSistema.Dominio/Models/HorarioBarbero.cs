using System.ComponentModel.DataAnnotations;

namespace CapponeSistema.Dominio.Models
{
    public class HorarioBarbero
    {
        public int Id { get; set; }

        [Required]
        public int BarberoId { get; set; }
        public Barbero? Barbero { get; set; }

        [Required]
        [Range(0, 6)] // 0 = Domingo, 1 = Lunes, ..., 6 = Sábado
        public int DiaSemana { get; set; }

        [Required]
        public TimeSpan CampanaInicio { get; set; } // Renombrado a TimeSpan mapeable
        public TimeSpan HoraInicio { get; set; }

        [Required]
        public TimeSpan HoraFin { get; set; }
    }
}