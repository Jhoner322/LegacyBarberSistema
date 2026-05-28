using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CapponeSistema.Infraestructura.Data;
using CapponeSistema.Dominio.Models;

namespace CapponeSistema.Web.Controllers
{
    public class AdminController : Controller
    {
        private readonly CapponeDbContext _context;

        public AdminController(CapponeDbContext context)
        {
            _context = context;
        }

        public IActionResult Login() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string usuario, string password)
        {
            if (usuario == "admin" && password == "Cappone2026")
            {
                HttpContext.Session.SetString("AdminSession", "Activa");
                return RedirectToAction(nameof(Dashboard));
            }
            ModelState.AddModelError("", "Credenciales inválidas.");
            return View();
        }

        // PANTALLA 6: Dashboard Integral de Citas
        public async Task<IActionResult> Dashboard()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("AdminSession"))) return RedirectToAction(nameof(Login));

            var hoy = DateTime.Today;
            var citas = await _context.Citas
                .Include(c => c.Barbero)
                .Include(c => c.Servicio)
                .OrderBy(c => c.HoraInicio)
                .ToListAsync();

            // Cálculo analítico de métricas del MVP
            var citasHoy = citas.Where(c => c.Fecha.Date == hoy.Date && c.Estado != "cancelada").ToList();
            ViewBag.CitasHoyCount = citasHoy.Count;
            ViewBag.IngresosHoy = citasHoy.Sum(c => c.Precio);
            ViewBag.PendientesCount = citas.Count(c => c.Estado == "pendiente");
            ViewBag.TasaOcupacion = 20 > 0 ? (int)((citasHoy.Count / 20.0) * 100) : 0;

            return View(citas);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(int id, string nuevoEstado)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("AdminSession"))) return RedirectToAction(nameof(Login));

            var cita = await _context.Citas.FindAsync(id);
            if (cita != null)
            {
                if (cita.Estado == "completada" && nuevoEstado == "cancelada")
                {
                    TempData["ErrorAdmin"] = "Invariante INV-08 violada: No se puede cancelar una cita completada.";
                    return RedirectToAction(nameof(Dashboard));
                }

                cita.Estado = nuevoEstado;
                cita.FechaModifica = DateTime.Now;

                // Registro automático de pago en Efectivo si se completa en local (RF-05)
                if (nuevoEstado == "completada")
                {
                    bool yaPagado = await _context.Pagos.AnyAsync(p => p.CitaId == cita.Id);
                    if (!yaPagado)
                    {
                        var pagoEfectivo = new Pago { CitaId = cita.Id, Metodo = "Efectivo", Monto = cita.Precio };
                        _context.Pagos.Add(pagoEfectivo);
                    }
                }

                await _context.SaveChangesAsync();
                TempData["ToastMsgAdmin"] = $"✓ Registro {cita.Codigo} actualizado a {nuevoEstado}.";
            }
            return RedirectToAction(nameof(Dashboard));
        }

        // PANTALLA 7: Modificación de Catálogo
        public async Task<IActionResult> Servicios()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("AdminSession"))) return RedirectToAction(nameof(Login));
            return View(await _context.Servicios.ToListAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GuardarServicio(int id, decimal precio, int duracion)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("AdminSession"))) return RedirectToAction(nameof(Login));

            var servicio = await _context.Servicios.FindAsync(id);
            if (servicio != null && precio > 0 && duracion > 0)
            {
                servicio.Precio = precio;
                servicio.DuracionMin = duracion;
                await _context.SaveChangesAsync();
                TempData["ToastMsg"] = $"✓ Catálogo actualizado: {servicio.Nombre}.";
            }
            return RedirectToAction(nameof(Servicios));
        }

        // MÓDULO REPORTES: Rendimiento y Analítica de Negocio (RF-09 y RF-10)
        [HttpGet("Admin/Reportes")] // Asegura la ruta limpia de administración
        public async Task<IActionResult> Reportes()
        {
            // 1. Muro de Seguridad: Si no hay sesión, expulsa al Login
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("AdminSession")))
                return RedirectToAction(nameof(Login));

            // 2. Reporte Financiero (RF-09): Ingresos por Barbero filtrando por Invariante INV-13
            ViewBag.IngresosPorBarbero = await _context.Citas
                .Where(c => c.Estado == "completada")
                .Include(c => c.Barbero)
                .GroupBy(c => c.Barbero!.Nombre)
                .Select(g => new {
                    Barbero = g.Key,
                    Total = g.Sum(c => c.Precio),
                    Cantidad = g.Count()
                })
                .ToListAsync();

            // 3. Buzón de Calidad (RF-10): Carga Previa (Eager Loading) de las Reseñas con sus relaciones
            // Nota: Usamos el DbSet '_context.Reseñas' tal como está mapeado en tu base de datos CapponeDB
            var listadoResenias = await _context.Reseñas
                .Include(r => r.Cita)
                .Include(r => r.Barbero)
                .OrderByDescending(r => r.FechaReseña)
                .ToListAsync();

            // 4. Enviamos el listado de reseñas como el modelo principal a la vista Reportes.cshtml
            return View(listadoResenias);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Remove("AdminSession");
            return RedirectToAction(nameof(Login));
        }
    }
}