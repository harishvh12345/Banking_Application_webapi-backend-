
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Insurance_webapi.Models;

namespace Insurance_webapi.Interface
{
    public interface IClaimModelRepository
    {
        Task<ClaimModel?> CreateClaimAsync(ClaimDto claimDto);
        Task<IEnumerable<ClaimHistoryDto>> GetClaimHistoryAsync(ClaimSortOption sortOption);
        Task<IEnumerable<ClaimHistoryDto>> GetClaimHistoryAsync(int userId, ClaimSortOption sortOption);
        Task<ClaimModel?> GetCLaimDetailsAsync(int claimid);
        Task<IEnumerable<ClaimModel>> getallclaimsAsync();
        Task<IEnumerable<ClaimModel>> GetpendingclaimsAsync();
        Task<string> GetMaxAmtAsync(int policyid);
        Task<IEnumerable<PolicyModel>> GetPoliciesByUserIdAsync(int userid);
        Task<IEnumerable<ClaimModel>> GetClaimsAsync(int policyId);


    }
}
