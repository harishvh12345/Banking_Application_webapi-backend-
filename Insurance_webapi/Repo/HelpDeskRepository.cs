using Insurance_webapi.Data;
using Insurance_webapi.Interface;
using Insurance_webapi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Insurance_webapi.Repo
{
    public class HelpDeskRepository : IHelpDeskRepository
    {
        private readonly ApplicationDbContext _context;
        public HelpDeskRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<ClaimModel>> GetClaimDetailsByUser(string PolicyNo, string PhnNo)
        {
            return await _context.claimmodel.Include(u => u.Policy)
                    .Where(c => c.Policy.PolicyNumber == PolicyNo && c.Policy.User.PhoneNumber == PhnNo).ToListAsync();
        }

        public async Task<int> GetUserId(string PolicyNo, string PhnNo)
        {
            return await _context.claimmodel.Include(u => u.Policy)
                        .Where(c => c.Policy.PolicyNumber == PolicyNo && c.Policy.User.PhoneNumber == PhnNo).Select(p => p.Policy.UserId).FirstOrDefaultAsync();
        }
    }
}