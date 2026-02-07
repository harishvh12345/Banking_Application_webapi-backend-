using Insurance_webapi.Data;
using Insurance_webapi.Interface;
using Insurance_webapi.Models;
using Microsoft.EntityFrameworkCore;


namespace Insurance_webapi.Repo
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;
        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetUser(string email)
        {
            return await _context.Users.SingleOrDefaultAsync(x => x.Email == email);
        }

        public async Task<User?> GetUser(int userId)
        {
            return await _context.Users.SingleOrDefaultAsync(x => x.Id == userId);
        }

        public async Task<bool> HasAnyUserAsync(string email)
        {
            return await _context.Users.AnyAsync(u => u.Email == email);
        }
    }
}