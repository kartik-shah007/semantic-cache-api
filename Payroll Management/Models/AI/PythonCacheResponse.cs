namespace Payroll_Management.Models.AI
{
    public class PythonCacheResponse
    {
        public string Source { get; set; } = string.Empty;
        public string Answer { get; set; } = string.Empty;
        public string Matched_Previous_Prompt { get; set; } = string.Empty;
        public double Distance_Score { get; set; }
    }
}
