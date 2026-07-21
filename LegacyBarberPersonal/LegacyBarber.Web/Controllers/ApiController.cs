using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LegacyBarber.Aplicacion.Services;
using LegacyBarber.Infraestructura.Data;
using LegacyBarber.Dominio.Models;
using LegacyBarber.Aplicacion.Services.Dtos;

namespace LegacyBarber.Web.Controllers
{
    [ApiController]
    [Route("api")]
    public class ApiController : ControllerBase
    {
        private readonly IReservaService _reservaService;
        private readonly CapponeDbContext _context;

        public ApiController(IReservaService reservaService, CapponeDbContext context)
        {
            _reservaService = reservaService;
            _context = context;
        }

        [HttpGet("horarios")]
        public async Task<IActionResult> GetHorarios(int barberoId, DateTime fecha, int servicioId)
        {
            // Validaci�n preventiva
            if (barberoId <= 0 || servicioId <= 0)
                return BadRequest("ID de barbero o servicio inv�lido.");

            var horarios = await _reservaService.ObtenerHorariosDisponiblesAsync(barberoId, fecha, servicioId);

            // Si la respuesta es nula, retornamos NotFound
            if (horarios == null) return NotFound();

            return Ok(horarios);
        }

        [HttpPost("reservas")]
        public async Task<IActionResult> CrearReserva([FromBody] ReservaRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // INV-02: Validar que la fecha no sea pasada
            if (request.Fecha < DateTime.Today)
                return BadRequest("No se pueden crear reservas para fechas pasadas.");

            try
            {
                var cita = new Cita
                {
                    BarberoId = request.BarberoId,
                    ServicioId = request.ServicioId,
                    Fecha = request.Fecha,
                    HoraInicio = TimeSpan.Parse(request.Hora),
                    HoraFin = TimeSpan.Parse(request.Hora).Add(TimeSpan.FromMinutes(30)),
                    Estado = "pendiente",
                    NombreCliente = request.NombreCliente,
                    Telefono = request.Telefono,
                    Email = request.Email
                };

                _context.Citas.Add(cita);
                await _context.SaveChangesAsync();

                return Created($"/api/reservas/{cita.Id}", cita);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("resenias")]
        public async Task<IActionResult> CrearResenia([FromBody] ReseniaDto request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var cita = await _context.Citas.FindAsync(request.CitaId);
                if (cita == null)
                    return NotFound("Cita no encontrada.");

                if (cita.Estado != "completada")
                    return BadRequest("Solo se pueden crear resenias para citas completadas.");

                var existeResenia = await _context.Resenias.AnyAsync(r => r.CitaId == cita.Id);
                if (existeResenia)
                    return BadRequest("Ya existe una resenia para esta cita.");

                var resenia = new Resenia
                {
                    CitaId = request.CitaId,
                    BarberoId = cita.BarberoId,
                    Calificacion = request.Calificacion,
                    Comentario = request.Comentario,
                    FechaResenia = DateTime.Now
                };

                _context.Resenias.Add(resenia);
                await _context.SaveChangesAsync();

                return Created($"/api/resenias/{resenia.Id}", resenia);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
