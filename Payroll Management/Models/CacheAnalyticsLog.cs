using System.ComponentModel.DataAnnotations;

namespace Payroll_Management.Models
{
    public class CacheAnalyticsLog
    {
        [Key]
        public int Id { get; set; }
        public string TenantId { get; set; } = string.Empty;
        public int PromptLength { get; set; }
        public bool WasCached { get; set; }
        public int TokensSaved { get; set; }
        public decimal EstimatedCostSaved { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}
