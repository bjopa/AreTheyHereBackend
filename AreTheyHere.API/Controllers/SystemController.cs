using AreTheyHere.Services;
using Microsoft.AspNetCore.Mvc;

namespace AreTheyHere.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SystemController : ControllerBase
    {
        private readonly EmployeePresenceService _presenceService;

        public SystemController(EmployeePresenceService presenceService)
        {
            _presenceService = presenceService;
        }

        [HttpGet("health")]
        public IActionResult HealthCheck()
        {
            return Ok(new { status = "Healthy", timestamp = DateTime.UtcNow });
        }

        [HttpGet("network-test")]
        public async Task<IActionResult> TestNetworkConnection()
        {
            var isConnected = await _presenceService.TestNetworkConnectionAsync();
            return Ok(new { networkConnected = isConnected });
        }
    }
}
