
using Microsoft.AspNetCore.Mvc;
using Insurance_webapi.Models;

namespace Insurance_webapi.Interface
{
    public interface IHelpDeskRepository
    {
        Task<IEnumerable<ClaimModel>> GetClaimDetailsByUser(string PolicyNo, string PhnNo);
        Task<int> GetUserId(string PolicyNo, string PhnNo);

    }
}
