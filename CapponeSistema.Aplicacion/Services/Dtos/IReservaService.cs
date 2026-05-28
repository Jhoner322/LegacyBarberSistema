using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CapponeSistema.Dominio.Models;
using CapponeSistema.Aplicacion.Services.Dtos;

namespace CapponeSistema.Aplicacion.Services
{
    public interface IReservaService
    {
        Task<IEnumerable<Barbero>> ObtenerBarberosActivosAsync();
        Task<IEnumerable<Servicio>> ObtenerServiciosActivosAsync();
        Task<IEnumerable<string>> ObtenerHorariosDisponiblesAsync(int barberoId, DateTime fecha, int servicioId);
        Task<Cita?> RegistrarCitaAsync(ReservaRequest request);
    }
}