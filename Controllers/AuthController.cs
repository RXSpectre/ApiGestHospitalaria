using ApiGestHospitalaria.Models;
using ApiGestHospitalaria.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiGestHospitalaria.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {

        private readonly AuthService _auth;

        public AuthController(AuthService auth) => _auth = auth;

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest req)
        {
            var res = await _auth.LoginAsync(req.Usuario, req.Password);
            if (res == null) return Unauthorized(new { message = "usuario o contraseña incorrectos" });
            return Ok(res);
        }
    }
}
