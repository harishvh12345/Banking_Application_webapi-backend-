using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

using Insurance_webapi.Data;
using Insurance_webapi.Models;
using Insurance_webapi.Interface;

namespace Insurance_webapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]


    public class AdminController : ControllerBase
    {
        private readonly IAdminRepository _adminRepository;
        public AdminController(IAdminRepository adminRepository)
        {
            _adminRepository = adminRepository;
        }
        // GET: api/policies/all
        [HttpGet("AllPolicies")]
        public async Task<IEnumerable<PolicyModel>> AllPoliciesAdmin()
        {
            return await _adminRepository.AllPoliciesAdminAsync();
        }
        // GET: api/policies/{userId}
        [HttpGet]
        public async Task<IEnumerable<PolicyModel>> GetPolicies(int userId)
        {
            return await _adminRepository.GetPoliciesAsync(userId);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePolicy(int id)
        {
            var policy = await _adminRepository.DeletePolicyAsync(id);
            if (policy == null)
                return NotFound();

            return Ok(policy);
        }


        //POST: api/policies/claim

        // PUT: api/policies/claim/{id}/approve
        //[HttpPut("claim/{id}/approve")]
        //public async Task<IActionResult> ApproveClaim(int id, [FromBody] bool isApproved)
        //{
        //    var claim = await _context.claimmodel
        //        .Include(c => c.Policy)
        //        .FirstOrDefaultAsync(c => c.Id == id);
        //    if (claim == null)
        //        return NotFound("Claim not found.");
        //    claim.Status = isApproved ? "Approved" : "Rejected";
        //    if (isApproved)
        //    {
        //        claim.Policy.LastClaimed += claim.ClaimAmount;
        //        var totalClaimedAmount = claim.Policy.Claims
        //            .Where(c => c.Status == "Approved")
        //            .Sum(c => c.ClaimAmount);
        //        var maxClaimAllowed = 0.9m * claim.Policy.SumInsured;
        //        if (totalClaimedAmount > maxClaimAllowed)
        //            return BadRequest($"Total claimed amount exceeds the allowed limit of 90% of the sum insured (Max allowed: {maxClaimAllowed})");
        //    }
        //    await _context.SaveChangesAsync();
        //    return NoContent();
        //}

        [HttpPut("approveclaim/{id}")]
        public async Task<IActionResult> ApproveClaim(int id, [FromBody] ClaimApprovalDTO approvalDTO)
        {
            var claimMessage = await _adminRepository.ApproveClaimAsync(id, approvalDTO);
            if (claimMessage == null)
                return NotFound("Claim not found.");

            if (claimMessage != null && claimMessage != "")
            {
                return BadRequest(claimMessage);
            }

            return NoContent();
        }

        [HttpGet("PendingClaimsCount")]
        public async Task<int> GetPendingClaimsCount()
        {
            return await _adminRepository.PendingClaimsCountAsync();
        }

        [HttpGet("UserDetails")]
        public async Task<User> UserDetailsAsync(string phnNo, string EmailId)
        {
            if (phnNo != null && EmailId != null)
            {
                return await _adminRepository.UserDetailsAsync(phnNo, EmailId);
            }
            else
                return null;
        }
    }
}