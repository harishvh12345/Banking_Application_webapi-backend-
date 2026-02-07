using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Insurance_webapi.Data;
using Insurance_webapi.Models;
using Microsoft.AspNetCore.Authorization;
using Prometheus;
using Swashbuckle.Swagger.Annotations;
using Insurance_webapi.Interface;
using Insurance_webapi.Repo;


namespace Insurance_webapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]

    public class ClaimModelController : ControllerBase
    {
        private readonly IPolicyModelRepository _policyModelRepository;
        private readonly IClaimModelRepository _claimModelRepository;
        public ClaimModelController(IPolicyModelRepository policyModelRepository, IClaimModelRepository claimModelRepository)
        {
            _policyModelRepository = policyModelRepository;
            _claimModelRepository = claimModelRepository;
        }


        [HttpPost("claimamount")]
        [AllowAnonymous]

        public async Task<IActionResult> CreateClaim([FromBody] ClaimDto claimDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var policy = await _policyModelRepository.GetPolicyByIdWithClaimsAsync(claimDto.PolicyId);
            if (policy == null)
                return NotFound("Policy not found.");
            if (policy.Claims.Count >= 3)
                return BadRequest("This policy has already reached the maximum number of claims allowed.");
            // Determine the maximum claim amount based on policy type
            decimal maxClaimAllowed = policy.PolicyType == PolicyType.Basic
                ? 0.7m * policy.SumInsured  // 70% for basic policies (PolicyType = "1")
                : 0.9m * policy.SumInsured; // 90% for premium policies (PolicyType = "0")
                                            // Calculate the total claimed amount, including the current claim
            var totalClaimedAmount = policy.LastClaimed + claimDto.ClaimAmount;
            if (totalClaimedAmount > maxClaimAllowed)
                return BadRequest($"Total claimed amount exceeds the allowed limit of {maxClaimAllowed:C} for this policy.");
            var claim = await _claimModelRepository.CreateClaimAsync(claimDto);
            return CreatedAtAction(nameof(CreateClaim), new { id = claim.Id }, claim);
        }

        [HttpGet("claim-history")]
        public async Task<IActionResult> GetClaimHistory(ClaimSortOption sortOption)
        {
            var claims = await _claimModelRepository.GetClaimHistoryAsync(sortOption);
            if (!claims.Any())
                return NotFound("No claims found for the specified user.");

            return Ok(claims);
        }

        [HttpGet("claimhistory")]
        public async Task<IActionResult> GetClaimHistory(int userId, ClaimSortOption sortOption)
        {
            var userClaims = await _claimModelRepository.GetClaimHistoryAsync(userId, sortOption);
            if (!userClaims.Any())
            {
                return NotFound("No claims found for this user.");
            }

            return Ok(userClaims);
        }

        [HttpGet("GetCLaimDetails")]
        public async Task<ClaimModel?> GetCLaimDetails(int claimid)
        {
            return await _claimModelRepository.GetCLaimDetailsAsync(claimid);
        }


        [HttpGet("Getallclaims")]
        public async Task<IEnumerable<ClaimModel>> getallclaims()
        {
            return await _claimModelRepository.getallclaimsAsync();
        }
        // GET: api/policies/claims
        [HttpGet("claim")]
        public async Task<IEnumerable<ClaimModel>> GetClaims(int policyId)
        {
            return await _claimModelRepository.GetClaimsAsync(policyId);
        }

        [HttpGet("GetPendingClaims")]
        public async Task<IEnumerable<ClaimModel>> Getpendingclaims()
        {
            return await _claimModelRepository.GetpendingclaimsAsync();
        }

        [HttpGet("GetMaxAmt")]
        public async Task<string> GetMaxAmt(int policyid)
        {
            if (!ModelState.IsValid)
                return "Policy not found";
            var res = await _claimModelRepository.GetMaxAmtAsync(policyid);
            return res;
        }

        //claimmodel gelpdesk

        [HttpGet("GetPoliciesByUserId")]
        public async Task<IEnumerable<PolicyModel>> GetPoliciesByUserId(int userid)
        {
            return await _claimModelRepository.GetPoliciesByUserIdAsync(userid);
        }

    }
}