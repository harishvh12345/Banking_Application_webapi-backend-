using Microsoft.AspNetCore.Mvc;
using Insurance_webapi.Models;

namespace Insurance_webapi.Interface
{
    public interface IPolicyModelRepository
    {
        Task<PolicyModel?> CreateNewPolicy(PolicyDto policyDTO);
        Task<PolicyModel?> GetPolicyById(int id);
        Task<PolicyModel?> GetPolicyByUserId(int id);
        Task<PolicyModel?> UpdatePolicy(int id, PolicyDto policyDTO);
        Task<PolicyModel?> DeletePolicy(int id);
        Task<PolicyModel?> GetPolicyByIdWithClaimsAsync(int id);

    }
}
