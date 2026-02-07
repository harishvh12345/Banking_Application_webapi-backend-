using Microsoft.AspNetCore.Http;

using Microsoft.AspNetCore.Mvc;

using Microsoft.EntityFrameworkCore;

using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Authorization;

using Insurance_webapi.Data;

using Insurance_webapi.Models;

using Insurance_webapi.Interface;

namespace Insurance_webapi.Controllers

{

    [Route("api/[controller]")]

    [ApiController]

    [Authorize]

    public class PolicyModelController : ControllerBase

    {

        private readonly IPolicyModelRepository _policyModelRepository;

        private readonly IUserRepository _userRepository;

        private readonly ApplicationDbContext _context;


        public PolicyModelController(IPolicyModelRepository policyModelRepository, IUserRepository userRepository, ApplicationDbContext context)

        {

            _policyModelRepository = policyModelRepository;

            _userRepository = userRepository;

            _context = context;

        }

        [HttpPost("newpolicywithreg")]

        public async Task<IActionResult> CreateNewPolicy([FromBody] PolicyDto policyDTO)

        {

            // Retrieve user by user ID from DTO

            var user = await _userRepository.GetUser(policyDTO.UserId);

            if (user == null)

                return NotFound("User not found");

            var policy = await _policyModelRepository.CreateNewPolicy(policyDTO);

            return CreatedAtAction(nameof(GetPolicyById), new { id = policy.Id }, policy);

        }

        [HttpGet("check/{id}")]

        public async Task<IActionResult> GetPolicyById(int id)

        {

            var policy = await _policyModelRepository.GetPolicyById(id);

            if (policy == null)

                return NotFound("Policy not found");

            return Ok(policy);

        }

        [HttpGet("GetbyuserID/{id}")]

        public async Task<IActionResult> GetPolicyByUserId(int id)

        {

            var policy = await _policyModelRepository.GetPolicyByUserId(id);

            if (policy == null)

                return NotFound("Policy not found");

            return Ok(policy);

        }

        [HttpPut("editpolicy/{id}")]

        public async Task<IActionResult> UpdatePolicy(int id, [FromBody] PolicyDto policyDTO)

        {

            var policy = await _policyModelRepository.UpdatePolicy(id, policyDTO);

            if (policy == null)

                return NotFound("Policy not found.");

            return NoContent(); // 204 No Content

        }

        [HttpDelete("deletepolicy/{id}")]

        public async Task<IActionResult> DeletePolicy(int id)

        {

            var policy = await _policyModelRepository.DeletePolicy(id);

            if (policy == null)

                return NotFound("Policy not found.");

            return NoContent(); // 204 No Content

        }

        [HttpGet("api/policies/search")]

        public IActionResult SearchPolicy(string policyNumber)

        {

            var policy = _context.policymodel.FirstOrDefault(p => p.PolicyNumber == policyNumber);

            if (policy == null)

            {

                return NotFound(new { message = "Policy not found" });

            }

            return Ok(policy);

        }

    }

}

