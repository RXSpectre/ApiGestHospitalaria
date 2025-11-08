using ApiGestHospitalaria.Models;
using ApiGestHospitalaria.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiGestHospitalaria.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CampaniaController : ControllerBase
    {

        private readonly CampaniaService _campaniaService;

        public CampaniaController(CampaniaService campaniaService)
        {
            _campaniaService = campaniaService;
        }

        // POST api/campania/buscar
        [HttpPost("consultar")]
        public async Task<IActionResult> BuscarCampanias([FromBody] ConsultarCampaniaRequest request)
        {
            if (request.FechaInicio == default || request.FechaFin == default)
                return BadRequest("Los rangos de fecha son obligatorios");

            var result = await _campaniaService.ConsultarCampaniasAsync(request);
            return Ok(result);
        }

        // GET api/campania/{idCampania}/personal
        [HttpGet("{idCampania}/personal")]
        public async Task<IActionResult> ConsultarPersonal(int idCampania)
        {
            var result = await _campaniaService.ConsultarPersonalAsync(idCampania);
            return Ok(result);
        }

        // GET api/campania/{idCampania}/productos
        [HttpGet("{idCampania}/productos")]
        public async Task<IActionResult> ConsultarProductos(int idCampania)
        {
            var result = await _campaniaService.ConsultarProductosAsync(idCampania);
            return Ok(result);
        }

        // GET api/campania/{idCampania}/objetivos
        [HttpGet("{idCampania}/objetivos")]
        public async Task<IActionResult> ConsultarObjetivos(int idCampania)
        {
            var result = await _campaniaService.ConsultarObjetivosAsync(idCampania);
            return Ok(result);
        }

        // GET api/campania/{idCampania}/centros
        [HttpGet("{idCampania}/centros")]
        public async Task<IActionResult> ConsultarCentros(int idCampania)
        {
            var result = await _campaniaService.ConsultarCentrosAsync(idCampania);
            return Ok(result);
        }

        [HttpPost("insertar")]
        public async Task<IActionResult> InsertarCampania([FromBody] CampaniaMantRequest request)
        {
            //// Este bloque muestra qué propiedad está causando el error
            //if (!ModelState.IsValid)
            //{
            //    return BadRequest(ModelState);
            //}

            var response = await _campaniaService.InsertarCampaniaAsync(request);

            if (response.CodRespuesta == 1)
                return Ok(response);

            return BadRequest();
        }


        [HttpPost("editar")]
        public async Task<IActionResult> EditarCampania([FromBody] CampaniaMantRequest request)
        {

            var response = await _campaniaService.EditarCampaniaAsync(request);

            if (response.CodRespuesta == 1)
                return Ok(response);

            return BadRequest();
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> EliminarCampania([FromBody] CampaniaMantRequest request)
        {

            var response = await _campaniaService.EliminarCampaniaAsync(request);

            if (response.CodRespuesta == 1)
                return Ok(response);

            return BadRequest();
        }

    }
}
