
using Insurance_webapi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Insurance_webapi.Data;
using Insurance_webapi.Interface;
using Insurance_webapi.Models;

namespace Insurance_webapi.Repo
{
    public class AdminRepository : IAdminRepository
    {
        private readonly ApplicationDbContext _context;
        public AdminRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        //public async Task<IEnumerable<PolicyModel>> AllPoliciesAdminAsync()
        //{
        //    var policy= await _context.policymodel.Include(x => x.User)
        //.ToListAsync();
        //    return policy;
        //}
        public async Task<IEnumerable<PolicyModel>> AllPoliciesAdminAsync()
        {
            // Manually project the data to control the shape and avoid circular references
            var policies = await _context.policymodel.Include(u => u.User).Where(u => !u.IsDisables)
                .Select(p => new PolicyModel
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
                })
                .ToListAsync();

            return policies;
        }

        public async Task<string?> ApproveClaimAsync(int id, [FromBody] ClaimApprovalDTO approvalDTO)
        {
            // Fetch the claim along with its related policy
            var claim = await _context.claimmodel
                                       .Include(c => c.Policy)
                                       .FirstOrDefaultAsync(c => c.Id == id);
            if (claim == null)
                return null;
            if (approvalDTO.IsApproved)
            {
                // Approving the claim
                claim.Status = "Approved";
                claim.Policy.LastClaimed += claim.ClaimAmount;
                // Calculate the total claimed amount for the policy
                var totalClaimedAmount = claim.Policy.Claims
                    .Where(c => c.Status == "Approved")
                    .Sum(c => c.ClaimAmount);
                var maxClaimAllowed = 0.9m * claim.Policy.SumInsured; // 90% of the sum insured
                if (totalClaimedAmount > maxClaimAllowed)
                {
                    return $"Total claimed amount exceeds the allowed limit of 90% of the sum insured (Max allowed: {maxClaimAllowed}).";
                }
                await _context.SaveChangesAsync();
                return ""; // Successfully approved the claim
            }
            else
            {
                // Rejecting the claim
                if (string.IsNullOrWhiteSpace(approvalDTO.RejectionReason))
                {
                    return "Rejection reason is required.";
                }
                claim.Status = "Rejected";
                claim.RejectedReason = approvalDTO.RejectionReason; // Assuming the Claim model has this property
                await _context.SaveChangesAsync();
                return ""; // Successfully rejected the claim
            }
        }

        public async Task<PolicyModel?> DeletePolicyAsync(int id)
        {
            var policy = await _context.policymodel.FindAsync(id);
            if (policy == null)
                return null;
            _context.policymodel.Remove(policy);
            await _context.SaveChangesAsync();

            return policy;
        }

        public async Task<IEnumerable<PolicyModel>> GetPoliciesAsync(int userId)
        {
            return await _context.policymodel
                .Where(p => p.UserId == userId)
                .ToListAsync();
        }

        public async Task<int> PendingClaimsCountAsync()
        {
            return await _context.claimmodel.Where(x => x.Status == "Pending").CountAsync();
        }

        public async Task<User> UserDetailsAsync(string phnNo, string EmailId)
        {
            if (phnNo != null && EmailId != null)
            {
                var User = await _context.Users.Where(x => x.PhoneNumber == phnNo && x.Email == EmailId).FirstOrDefaultAsync();
                if (User != null)
                    return User;
                else
                    return null;
            }
            else
            {
                return null;
            }
        }
    }
}