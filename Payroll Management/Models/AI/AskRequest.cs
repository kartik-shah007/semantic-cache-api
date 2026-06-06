namespace Payroll_Management.Models.AI
{
    public class AskRequest
    {
        public required string Prompt { get; set; }

        // Optional image file
        public IFormFile? Image { get; set; }
    }
}
