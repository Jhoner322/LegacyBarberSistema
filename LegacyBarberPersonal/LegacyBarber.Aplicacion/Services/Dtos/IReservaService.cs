using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using LegacyBarber.Dominio.Models;
using LegacyBarber.Aplicacion.Services.Dtos;

namespace LegacyBarber.Aplicacion.Services
{
    public interface IReservaService
    {
        Task<IEnumerable<Barbero>> ObtenerBarberosActivosAsync();
        Task<IEnumerable<Servicio>> ObtenerServiciosActivosAsync();
        Task<IEnumerable<string>> ObtenerHorariosDisponiblesAsync(int barberoId, DateTime fecha, int servicioId);
        Task<Cita?> RegistrarCitaAsync(ReservaRequest request);
    }
}
