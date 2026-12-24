using Microsoft.AspNetCore.Mvc;
using MiniCrm.Application.Notifications.GetMetrics;

namespace MiniCrm.Api.Controllers
{
    [ApiController]
    [Route("api/metrics")]
    public class MetricsController : ControllerBase
    {
        private readonly GetMetricsHandler _getMetricsHandler;

        public MetricsController(GetMetricsHandler getMetricsHandler)
        {
            _getMetricsHandler = getMetricsHandler;
        }

        // GET api/metrics -> totals for the dashboard
        [HttpGet]
        public async Task<IActionResult> GetMetrics(CancellationToken cancellationToken)
        {
            var metrics = await _getMetricsHandler.HandleAsync(new GetMetricsQuery(), cancellationToken);

            return Ok(metrics);
        }
    }
}
