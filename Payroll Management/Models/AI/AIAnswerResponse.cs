namespace Payroll_Management.Models.AI
{
    public class AIAnswerResponse
    {
        public string Answer { get; set; } = string.Empty;
        public bool WasCached { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
