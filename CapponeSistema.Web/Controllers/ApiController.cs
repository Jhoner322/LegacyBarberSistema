using Microsoft.AspNetCore.Mvc;
using CapponeSistema.Aplicacion.Services;

namespace CapponeSistema.Web.Controllers
{
    [ApiController]
    [Route("api")]
    public class ApiController : ControllerBase
    {
        private readonly IReservaService _reservaService;

        public ApiController(IReservaService reservaService)
        {
            _reservaService = reservaService;
        }

        [HttpGet("horarios")]
        public async Task<IActionResult> GetHorarios(int barberoId, DateTime fecha, int servicioId)
        {
            var horarios = await _reservaService.ObtenerHorariosDisponiblesAsync(barberoId, fecha, servicioId);
            return Ok(horarios);
        }
    }
}