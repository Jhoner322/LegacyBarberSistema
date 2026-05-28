using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using CapponeSistema.Infraestructura.Data;
using CapponeSistema.Dominio.Models;
using CapponeSistema.Aplicacion.Services;
using CapponeSistema.Aplicacion.Services.Dtos;

namespace CapponeSistema.Infraestructura.Services
{
    public class ReservaService : IReservaService
    {
        private readonly CapponeDbContext _context;

        public ReservaService(CapponeDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Barbero>> ObtenerBarberosActivosAsync() =>
            await _context.Barberos.Where(b => b.Activo).ToListAsync();

        public async Task<IEnumerable<Servicio>> ObtenerServiciosActivosAsync() =>
            await _context.Servicios.Where(s => s.Activo).ToListAsync();

        public async Task<IEnumerable<string>> ObtenerHorariosDisponiblesAsync(int barberoId, DateTime fecha, int servicioId)
        {
            var slotsDisponibles = new List<string>();
            int diaSemana = (int)fecha.DayOfWeek;

            var horarioConfig = await _context.HorariosBarbero
                .FirstOrDefaultAsync(h => h.BarberoId == barberoId && h.DiaSemana == diaSemana);

            if (horarioConfig == null) return slotsDisponibles;

            var servicio = await _context.Servicios.FindAsync(servicioId);
            if (servicio == null) return slotsDisponibles;

            var citasReservadas = await _context.Citas
                .Where(c => c.BarberoId == barberoId && c.Fecha.Date == fecha.Date && c.Estado != "cancelada")
                .Select(c => new { c.HoraInicio, c.HoraFin })
                .ToListAsync();

            TimeSpan tempHora = horarioConfig.HoraInicio;
            while (tempHora + TimeSpan.FromMinutes(servicio.DuracionMin) <= horarioConfig.HoraFin)
            {
                TimeSpan tempFin = tempHora + TimeSpan.FromMinutes(servicio.DuracionMin);
                bool ocupado = citasReservadas.Any(c => tempHora < c.HoraFin && tempFin > c.HoraInicio);

                if (!ocupado)
                {
                    slotsDisponibles.Add(tempHora.ToString(@"hh\:mm"));
                }
                tempHora = tempHora.Add(TimeSpan.FromMinutes(30));
            }

            return slotsDisponibles;
        }

        public async Task<Cita?> RegistrarCitaAsync(ReservaRequest request)
        {
            if (!TimeSpan.TryParse(request.Hora, out TimeSpan horaInicio)) return null;

            var servicio = await _context.Servicios.FindAsync(request.ServicioId);
            if (servicio == null) return null;

            TimeSpan horaFin = horaInicio.Add(TimeSpan.FromMinutes(servicio.DuracionMin));

            // Doble control de seguridad en servidor antes de guardar
            bool yaExiste = await _context.Citas.AnyAsync(c =>
                c.BarberoId == request.BarberoId &&
                c.Fecha.Date == request.Fecha.Date &&
                c.HoraInicio == horaInicio &&
                c.Estado != "cancelada");

            if (yaExiste) return null;

            string codigoGenerado = "C" + new Random().Next(100000, 999999).ToString();

            var nuevaCita = new Cita
            {
                Codigo = codigoGenerado,
                BarberoId = request.BarberoId,
                ServicioId = request.ServicioId,
                NombreCliente = request.NombreCliente,
                Telefono = request.Telefono,
                Email = request.Email,
                Fecha = request.Fecha,
                HoraInicio = horaInicio,
                HoraFin = horaFin,
                Precio = servicio.Precio,
                Estado = "pendiente"
            };

            try
            {
                _context.Citas.Add(nuevaCita);
                await _context.SaveChangesAsync();

                // Cumplimiento del UC-04 simulado por consola
                Console.WriteLine($"[WHATSAPP SIMULATOR] Mensaje enviado a {request.Telefono}. Código: {codigoGenerado}");

                return nuevaCita;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}