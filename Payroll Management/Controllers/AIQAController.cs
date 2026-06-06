using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Payroll_Management.Interface;
using Payroll_Management.Models;
using Payroll_Management.Models.AI;

namespace Payroll_Management.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AIQAController : ControllerBase
    {
        private readonly ISemanticCacheService _cacheService;
        private readonly AppDbContext _context;

        public AIQAController(ISemanticCacheService cacheService, AppDbContext context)
        {
            _cacheService = cacheService;
            _context = context;
        }
        [HttpPost("AskQuestion")]
        public async Task<IActionResult> AskQuestion([FromForm] AskRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Prompt))
            {
                return BadRequest("Prompt is required.");
            }
            try
            {
                var tenantId = HttpContext.Items["TenantId"]?.ToString();
                if (string.IsNullOrEmpty(tenantId)) return Unauthorized("Tenant ID not found.");

                // Call our beautifully abstracted service!
                var result = await _cacheService.GetAnswerAsync(request, tenantId);

                // FEATURE 3: Log Analytics to SQL Server
                int tokensSaved = result.WasCached ? (request.Prompt.Length * 3) : 0; // Rough token estimation
                decimal costSaved = result.WasCached ? (tokensSaved * 0.00001m) : 0.00m; // Example pricing

                await _context.CacheAnalyticsLogs.AddAsync(new CacheAnalyticsLog
                {
                    TenantId = tenantId,
                    PromptLength = request.Prompt.Length,
                    WasCached = result.WasCached,
                    TokensSaved = tokensSaved,
                    EstimatedCostSaved = costSaved
                });
                await _context.SaveChangesAsync();

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = ex.Message });
            }
        }
    }
}
