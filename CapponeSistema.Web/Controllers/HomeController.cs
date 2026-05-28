using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CapponeSistema.Aplicacion.Services;
using CapponeSistema.Aplicacion.Services.Dtos;
using CapponeSistema.Infraestructura.Data;
using CapponeSistema.Dominio.Models;

namespace CapponeSistema.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IReservaService _reservaService;
        private readonly CapponeDbContext _context;

        public HomeController(IReservaService reservaService, CapponeDbContext context)
        {
            _reservaService = reservaService;
            _context = context;
        }

        // PÁGINA PRINCIPAL: Protegida con Muro de Autenticación
        public async Task<IActionResult> Index()
        {
            // REGLA DE INICIO: Si el cliente NO está autenticado, lo expulsamos al Login de inmediato
            if (User.Identity?.IsAuthenticated != true)
            {
                return RedirectToAction("Login", "Account");
            }

            ViewBag.Barberos = await _reservaService.ObtenerBarberosActivosAsync();
            ViewBag.Servicios = await _reservaService.ObtenerServiciosActivosAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reservar(ReservaRequest request)
        {
            if (!ModelState.IsValid) return RedirectToAction(nameof(Index));

            var citaCreada = await _reservaService.RegistrarCitaAsync(request);
            if (citaCreada == null)
            {
                TempData["ErrorConcurrencia"] = "Lo sentimos, el horario ya fue reservado por otro cliente.";
                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(nameof(Confirmacion), new { codigo = citaCreada.Codigo });
        }

        public async Task<IActionResult> Confirmacion(string codigo)
        {
            var cita = await _context.Citas
                .Include(c => c.Barbero)
                .Include(c => c.Servicio)
                .FirstOrDefaultAsync(c => c.Codigo == codigo);

            if (cita == null) return RedirectToAction(nameof(Index));
            return View(cita);
        }

        // =========================================================================
        // MÓDULO CONTROL DE CALIDAD: CAPTURA DE OPINIONES (RF-10 / INV-13)
        // =========================================================================

        [HttpGet("Home/Resenia")]
        public async Task<IActionResult> Resenia([FromQuery] string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
            {
                return RedirectToAction(nameof(Index));
            }

            // Buscamos la cita forzando el Eager Loading para mostrar al barbero en la interfaz
            var cita = await _context.Citas
                .Include(c => c.Barbero)
                .Include(c => c.Servicio)
                .FirstOrDefaultAsync(c => c.Codigo == codigo);

            // CONTROL DE INTEGRIDAD OPERACIONAL (INV-13)
            if (cita == null || cita.Estado != "completada")
            {
                TempData["ErrorReseña"] = "Acceso denegado: Solo se pueden calificar citas verificadas como completadas.";
                return RedirectToAction(nameof(Index));
            }

            return View("Resenia", cita); // Renderiza la vista pasando la entidad de la Cita
        }

        [HttpPost("Home/GuardarResenia")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GuardarResenia(string codigo, byte calificacion, string? comentario)
        {
            var cita = await _context.Citas.FirstOrDefaultAsync(c => c.Codigo == codigo);
            if (cita == null || cita.Estado != "completada") // INV-13
            {
                TempData["ErrorReseña"] = "Solo se pueden calificar citas completadas.";
                return RedirectToAction(nameof(Index));
            }

            // GARANTÍA DE UNICIDAD TRANSACCIONAL (INV-15)
            bool yaExiste = await _context.Reseñas.AnyAsync(r => r.CitaId == cita.Id);
            if (yaExiste)
            {
                TempData["ErrorReseña"] = "Esta cita ya cuenta con una calificación registrada.";
                return RedirectToAction(nameof(Index));
            }

            var nuevaReseña = new Reseña
            {
                CitaId = cita.Id,
                BarberoId = cita.BarberoId,
                Calificacion = calificacion, // INV-14 (Validado por el rango nativo byte)
                Comentario = comentario,
                FechaReseña = DateTime.Now
            };

            _context.Reseñas.Add(nuevaReseña); // Persistencia en tu DbSet original
            await _context.SaveChangesAsync();

            TempData["ExitoReseña"] = "¡Gracias por tu calificación! Registro inyectado en el buzón analítico.";
            return RedirectToAction(nameof(Index));
        }
    }
}