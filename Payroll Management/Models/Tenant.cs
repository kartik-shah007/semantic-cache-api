namespace Payroll_Management.Models
{
    public class Tenant
    {
        public int Id { get; set; }
        public string TenantId { get; set; } = string.Empty; // e.g., "tenant_xyz"
        public string ApiKey { get; set; } = string.Empty;   // e.g., "sk_live_123..."
        public bool IsActive { get; set; } = true;
    }
}
