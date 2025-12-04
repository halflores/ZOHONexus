using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace ZOHONexus.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HealthController : ControllerBase
    {
        private readonly HealthCheckService _healthCheckService;
        private readonly ILogger<HealthController> _logger;
        public HealthController(HealthCheckService healthCheckService, ILogger<HealthController> logger)
        {
            _healthCheckService = healthCheckService;
            _logger = logger;
        }

        [HttpGet]
        [HttpGet("check")]
        public async Task<IActionResult> Check()
        {
            try
            {
                var result = await _healthCheckService.CheckHealthAsync();

                _logger.LogInformation("?? Health check executed. Status: {Status}", result.Status);

                var response = new
                {
                    Status = result.Status.ToString(),
                    Timestamp = DateTime.UtcNow,
                    Duration = result.TotalDuration.TotalMilliseconds,
                    Checks = result.Entries.Select(e => new
                    {
                        Name = e.Key,
                        Status = e.Value.Status.ToString(),
                        Duration = e.Value.Duration.TotalMilliseconds,
                        Description = e.Value.Description
                    })
                };

                return result.Status == HealthStatus.Healthy
                    ? Ok(response)
                    : StatusCode(503, response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "? Error executing health check");
                return StatusCode(500, new { Status = "Error", Message = ex.Message });
            }
        }

        [HttpGet("wake")]
        public IActionResult Wake()
        {
            _logger.LogInformation("?? Wake-up call received at {Timestamp}", DateTime.UtcNow);

            return Ok(new
            {
                Status = "Awake",
                Timestamp = DateTime.UtcNow,
                Message = "Raven is now active and ready"
            });
        }

        [HttpGet("ready")]
        public async Task<IActionResult> Ready()
        {
            try
            {
                var result = await _healthCheckService.CheckHealthAsync();
                var isReady = result.Status == HealthStatus.Healthy || result.Status == HealthStatus.Degraded;

                _logger.LogInformation("?? Readiness check: {Status}", isReady ? "Ready" : "Not Ready");

                return isReady
                    ? Ok(new { Status = "Ready", Timestamp = DateTime.UtcNow })
                    : StatusCode(503, new { Status = "Not Ready", Timestamp = DateTime.UtcNow });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "? Error in readiness check");
                return StatusCode(500, new { Status = "Error", Message = ex.Message });
            }
        }
    }
}
