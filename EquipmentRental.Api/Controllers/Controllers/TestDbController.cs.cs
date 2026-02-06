using EquipmentRental.Api.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace EquipmentRental.Api.Controllers.Controllers
{
    [ApiController]
    [Route("api/v1/test-db")]
    public class TestDbController : ControllerBase
    {
        private readonly SqlConnectionFactory _factory;

        public TestDbController(SqlConnectionFactory factory)
        {
            _factory = factory;
        }

        [HttpGet]
        public IActionResult TestConnection()
        {
            try
            {
                using var conn = _factory.CreateConnection();
                conn.Open();
                return Ok("Conexión exitosa a SQL Server 🚀");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error de conexión: {ex.Message}");
            }
        }
    }
}
