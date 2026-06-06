using Payroll_Management.Models.AI;

namespace Payroll_Management.Interface
{
    public interface ISemanticCacheService
    {
        Task<AIAnswerResponse> GetAnswerAsync(AskRequest request, string tenantId);

    }
}
