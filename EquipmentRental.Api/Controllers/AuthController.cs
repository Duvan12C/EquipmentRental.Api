using EquipmentRental.Api.Common;
using EquipmentRental.Api.Models.Auth;
using EquipmentRental.Api.Services.Auth;
using Microsoft.AspNetCore.Mvc;


namespace EquipmentRental.Api.Controllers
{
    [ApiController]
    [Route("api/v1/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _service;

        public AuthController(IAuthService service)
        {
            _service = service;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var result = await _service.LoginAsync(request);

            // Caso 1: error inesperado
            if (result == null)
            {
                return StatusCode(500, new ApiResponse<string>
                {
                    Success = false,
                    Message = "Error interno del servidor"
                });
            }

            // Caso 2: credenciales inválidas (SP devolvió Mensaje)
            if (string.IsNullOrEmpty(result.Token))
            {
                return Unauthorized(new ApiResponse<string>
                {
                    Success = false,
                    Message = "USUARIO NO EXISTE"
                });
            }

            // Caso 3: login exitoso
            return Ok(new ApiResponse<LoginResponse>
            {
                Success = true,
                Message = "Login exitoso",
                Data = result
            });
        }

    }
}
