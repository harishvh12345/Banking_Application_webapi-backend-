using Microsoft.AspNetCore.Mvc;
using Insurance_webapi.Models;

namespace Insurance_webapi.Interface
{
    public interface IAdminRepository
    {
        Task<IEnumerable<PolicyModel>> AllPoliciesAdminAsync();
        Task<IEnumerable<PolicyModel>> GetPoliciesAsync(int userId);
        Task<PolicyModel?> DeletePolicyAsync(int id);
        Task<string?> ApproveClaimAsync(int id, [FromBody] ClaimApprovalDTO approvalDTO);
        Task<int> PendingClaimsCountAsync();
        Task<User> UserDetailsAsync(string phnNo, string EmailId);
    }
}