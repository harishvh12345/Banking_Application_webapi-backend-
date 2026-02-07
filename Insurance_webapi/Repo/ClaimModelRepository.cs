using Insurance_webapi.Data;
using Insurance_webapi.Interface;
using Insurance_webapi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Web.Http.ModelBinding;
using Insurance_webapi.Data;
using Insurance_webapi.Interface;
using Insurance_webapi.Models;

namespace Insurance_webapi.Repo
{
    public class ClaimModelRepository : IClaimModelRepository
    {
        private readonly ApplicationDbContext _context;
        public ClaimModelRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<ClaimModel?> CreateClaimAsync(ClaimDto claimDto)
        {
            // Map DTO to entity and add claim
            var claim = new ClaimModel
            {
                PolicyId = claimDto.PolicyId,
                ClaimDate = claimDto.ClaimDate,
                ClaimAmount = claimDto.ClaimAmount,
                Status = "Pending",
                Remarks = claimDto.Remarks
            };
            _context.claimmodel.Add(claim);
            await _context.SaveChangesAsync();
            return claim;
        }

        public async Task<IEnumerable<ClaimModel>> getallclaimsAsync()
        {
            var claims = await _context.claimmodel
                 .Include(c => c.Policy) // Include related policy details

                 .Select(c => new ClaimModel
                 {
                     Id = c.Id,
                     PolicyId = c.PolicyId,
                     ClaimDate = c.ClaimDate,
                     ClaimAmount = c.ClaimAmount,
                     Status = c.Status,
                     Remarks = c.Remarks,
                     RejectedReason = c.RejectedReason,
                     Policy = new PolicyModel
                     {
                         Id = c.PolicyId,
                         PolicyNumber = c.Policy.PolicyNumber
                     }
                 })
                 .ToListAsync();
            return claims;
        }

        public async Task<ClaimModel?> GetCLaimDetailsAsync(int claimid)
        {
            var ClaimList = await _context.claimmodel.Include(c => c.Policy).Where(u => u.Id == claimid).FirstOrDefaultAsync();

            if (ClaimList != null)
                return ClaimList;
            else
                return null;
        }

        public async Task<IEnumerable<ClaimHistoryDto>> GetClaimHistoryAsync(ClaimSortOption sortOption)
        {
            // Retrieve all claims related to a specific user
            var claims = await _context.claimmodel
                .Include(c => c.Policy) // Include related policy details

                .Select(c => new ClaimHistoryDto
                {
                    Id = c.Id,
                    PolicyNumber = c.Policy.PolicyNumber,
                    PolicyType = c.Policy.PolicyType,
                    ClaimDate = c.ClaimDate,
                    ClaimAmount = c.ClaimAmount,
                    Status = c.Status,
                    Remarks = c.Remarks
                })
                .ToListAsync();

            switch (sortOption)
            {
                case ClaimSortOption.DateAscending:
                    claims = claims.OrderBy(c => c.ClaimDate).ToList();
                    break;
                case ClaimSortOption.DateDescending:
                    claims = claims.OrderByDescending(c => c.ClaimDate).ToList();
                    break;
                case ClaimSortOption.AlphabeticalByStatus:
                    claims = claims.OrderBy(c => c.Status).ToList();
                    break;
                case ClaimSortOption.AlphabeticalByRemarks:
                    claims = claims.OrderBy(c => c.Remarks).ToList();
                    break;
                case ClaimSortOption.FirstInFirstOut:
                    claims = claims.OrderBy(c => c.Id).ToList();
                    break;
                default:
                    break;
            }

            return claims;
        }

        public async Task<IEnumerable<ClaimHistoryDto>> GetClaimHistoryAsync(int userId, ClaimSortOption sortOption)
        {
            var userClaims = await _context.claimmodel.Include(c => c.Policy).Where(c => c.Policy.UserId == userId)
                                           //.Where(x => x.Policy.UserId.Equals(userId))
                                           .Select(c => new ClaimHistoryDto
                                           {
                                               UserId = c.Policy.UserId,
                                               Id = c.Id,
                                               PolicyNumber = c.Policy.PolicyNumber,
                                               PolicyType = c.Policy.PolicyType,
                                               ClaimDate = c.ClaimDate,
                                               ClaimAmount = c.ClaimAmount,
                                               Status = c.Status,
                                               Remarks = c.Remarks,
                                               RejectedReason = c.RejectedReason
                                           })
                                           .ToListAsync();

            // Apply sorting based on the selected option
            switch (sortOption)
            {
                case ClaimSortOption.DateAscending:
                    userClaims = userClaims.OrderBy(c => c.ClaimDate).ToList();
                    break;
                case ClaimSortOption.DateDescending:
                    userClaims = userClaims.OrderByDescending(c => c.ClaimDate).ToList();
                    break;
                case ClaimSortOption.AlphabeticalByStatus:
                    userClaims = userClaims.OrderBy(c => c.Status).ToList();
                    break;
                case ClaimSortOption.AlphabeticalByRemarks:
                    userClaims = userClaims.OrderBy(c => c.Remarks).ToList();
                    break;
                case ClaimSortOption.FirstInFirstOut:
                    userClaims = userClaims.OrderBy(c => c.Id).ToList();
                    break;
                default:
                    break;
            }

            return userClaims;
        }

        public async Task<string> GetMaxAmtAsync(int policyid)
        {
            var policy = await _context.policymodel
                .Include(p => p.Claims)
                .FirstOrDefaultAsync(p => p.Id == policyid);
            if (policy == null)
                return "Policy Not Found";
            if (policy.Claims.Count >= 3)
                return "Maximum Claim Limit Reached for this Policy";
            // Determine the maximum claim amount based on policy type
            decimal maxClaimAllowed = policy.PolicyType == PolicyType.Basic
                ? 0.7m * policy.SumInsured  // 70% for basic policies (PolicyType = "1")
                : 0.9m * policy.SumInsured; // 90% for premium policies (PolicyType = "0")
                                            // Calculate the total claimed amount, including the current claim
            var totalClaimedAmount = policy.LastClaimed;
            if ((maxClaimAllowed - totalClaimedAmount) > 0)
                return (maxClaimAllowed - totalClaimedAmount).ToString();
            else return "Maximum Amount is Already Claimed for this Policy";
            // Map DTO to entity and add claim
        }


        public async Task<IEnumerable<ClaimModel>> GetpendingclaimsAsync()
        {
            return await _context.claimmodel.Include(c => c.Policy).Select(p => new ClaimModel
            {
                Id = p.Id,
                PolicyId = p.PolicyId,
                ClaimDate = p.ClaimDate,
                ClaimAmount = p.ClaimAmount,
                Status = p.Status,
                Remarks = p.Remarks,
                RejectedReason = p.RejectedReason,
                Policy = new PolicyModel
                {
                    Id = p.PolicyId,
                    PolicyNumber = p.Policy.PolicyNumber
                }
            }).
                Where(c => c.Status == "Pending").ToListAsync();
        }

        public async Task<IEnumerable<PolicyModel>> GetPoliciesByUserIdAsync(int userid)
        {
            return await _context.policymodel.Include(u => u.User).Where(u => u.UserId == userid && u.IsDisables == false).Select(p => new PolicyModel
            {
                Id = p.Id,
                PolicyNumber = p.PolicyNumber,
                SumInsured = p.SumInsured,
                LastClaimed = p.LastClaimed,
                PremiumAmount = p.PremiumAmount,
                ExpiryDate = p.ExpiryDate,
                Status = p.Status,
                PolicyType = p.PolicyType,
                // Only fetch specific user details instead of the entire User object
                User = new User
                {
                    Id = p.User.Id,
                    FirstName = p.User.FirstName,
                    Email = p.User.Email
                }
            }).ToListAsync();
        }
        public async Task<IEnumerable<ClaimModel>> GetClaimsAsync(int policyId)
        {
            return await _context.claimmodel
                .Where(c => c.PolicyId == policyId)
                .ToListAsync();
        }
    }
}