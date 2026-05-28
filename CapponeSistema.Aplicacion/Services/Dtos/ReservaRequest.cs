using System;
using System.ComponentModel.DataAnnotations;

namespace CapponeSistema.Aplicacion.Services.Dtos
{
    public class ReservaRequest
    {
        [Required]
        public int ServicioId { get; set; }

        [Required]
        public int BarberoId { get; set; }

        [Required]
        public DateTime Fecha { get; set; }

        [Required]
        public string Hora { get; set; } = string.Empty; // Captura el string "hh:mm" del botón seleccionado

        [Required, StringLength(100)]
        public string NombreCliente { get; set; } = string.Empty;

        [Required, RegularExpression(@"^\d{9}$")] // INV-03: Validación estricta de 9 dígitos
        public string Telefono { get; set; } = string.Empty;

        [EmailAddress]
        public string? Email { get; set; }
    }
}