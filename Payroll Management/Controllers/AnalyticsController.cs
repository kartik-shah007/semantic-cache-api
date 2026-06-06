using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Payroll_Management;
using Payroll_Management.Models;

namespace Payroll_Management.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AnalyticsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AnalyticsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("{tenantId}")]
        public async Task<IActionResult> GetAnalytics(string tenantId)
        {
            var logs = await _context.CacheAnalyticsLogs
                .AsNoTracking()
                .Where(l => l.TenantId == tenantId)
                .ToListAsync();

            var totalRequests = logs.Count;
            var cacheHits = logs.Count(l => l.WasCached);
            var hitRatio = totalRequests > 0 ? (double)cacheHits / totalRequests * 100 : 0;
            var totalTokensSaved = logs.Sum(l => l.TokensSaved);
            var totalMoneySaved = logs.Sum(l => l.EstimatedCostSaved);

            return Ok(new
            {
                TenantId = tenantId,
                TotalRequests = totalRequests,
                CacheHits = cacheHits,
                HitRatioPercentage = Math.Round(hitRatio, 2),
                TotalTokensSaved = totalTokensSaved,
                TotalMoneySaved = totalMoneySaved,
                RecentActivity = logs.OrderByDescending(l => l.Timestamp).Take(10)
            });
        }
    }
}
