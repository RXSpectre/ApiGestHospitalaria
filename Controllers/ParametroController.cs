using ApiGestHospitalaria.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiGestHospitalaria.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class ParametroController : ControllerBase
    {
        private readonly ParametroService _service;

        public ParametroController(ParametroService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] string codigo, [FromQuery] string? descrip_in = null)
        {
            if (string.IsNullOrWhiteSpace(descrip_in))
                descrip_in = ""; // o algún valor default para consulta general

            var lista = await _service.ObtenerParametrosAsync(codigo, descrip_in);
            return Ok(lista);
        }
    }
}
