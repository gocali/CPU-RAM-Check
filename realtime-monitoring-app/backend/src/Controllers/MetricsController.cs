using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Distributed;
using Newtonsoft.Json;

namespace RealtimeMonitoringApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MetricsController : ControllerBase
    {
        private readonly IDistributedCache _cache;

        public MetricsController(IDistributedCache cache)
        {
            _cache = cache;
        }

        [HttpGet("cpu")]
        public async Task<IActionResult> GetCpuUsage()
        {
            var cpuUsage = await _cache.GetStringAsync("cpu_usage");
            if (cpuUsage == null)
            {
                return NotFound("CPU usage data not found.");
            }
            return Ok(JsonConvert.DeserializeObject<decimal>(cpuUsage));
        }

        [HttpGet("ram")]
        public async Task<IActionResult> GetRamUsage()
        {
            var ramUsage = await _cache.GetStringAsync("ram_usage");
            if (ramUsage == null)
            {
                return NotFound("RAM usage data not found.");
            }
            return Ok(JsonConvert.DeserializeObject<decimal>(ramUsage));
        }
    }
}