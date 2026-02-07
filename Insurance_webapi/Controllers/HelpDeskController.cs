using Microsoft.AspNetCore.Http;

using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc;

using Microsoft.EntityFrameworkCore;

using Insurance_webapi.Data;

using Insurance_webapi.Interface;

namespace Insurance_webapi.Controllers

{

    [Route("api/[controller]")]

    [ApiController]

    [Authorize(Roles = "HelpDesk")]

    public class HelpDeskController : ControllerBase

    {

        private readonly IHelpDeskRepository _helpDeskRepository;

        public HelpDeskController(IHelpDeskRepository helpDeskRepository)

        {

            _helpDeskRepository = helpDeskRepository;

        }

        [HttpGet("GetClaimDetailsByUser")]

        public async Task<IActionResult> GetClaimDetailsByUser(string PolicyNo, string PhnNo)

        {

            var ClaimList = await _helpDeskRepository.GetClaimDetailsByUser(PolicyNo, PhnNo);

            if (ClaimList != null)

                return Ok(ClaimList);

            else

                return BadRequest();

        }

        [HttpGet("GetUserId")]

        public async Task<int> GetUserId(string PolicyNo, string PhnNo)

        {

            var userid = await _helpDeskRepository.GetUserId(PolicyNo, PhnNo);

            if (userid != 0)

                return userid;

            else return 0;

        }

    }

}

