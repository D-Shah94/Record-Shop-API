using Microsoft.AspNetCore.Mvc;
using RecordShopAPI.App.Data;

namespace RecordShopAPI.App.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class HealthController : ControllerBase
    {
        private readonly RecordShopDbContext _context;

        public HealthController(RecordShopDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetHealth()
        {
            try
            {
                var canConnect = await _context.Database.CanConnectAsync();
                if (canConnect)
                {
                    return Ok(new { status = "Healthy", database = "Connected" });
                }
                return StatusCode(503, new { status = "Unhealthy", database = "Disconnected" });
            }
            catch (Exception ex)
            {
                return StatusCode(503, new { status = "Unhealthy", error = ex.Message });
            }

        }
    }
}
