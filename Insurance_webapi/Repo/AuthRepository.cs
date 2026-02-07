using Insurance_webapi.Interface;
using Insurance_webapi.Models;
using Microsoft.AspNetCore.Mvc;
using Insurance_webapi.Data;
using Insurance_webapi.Interface;
using Insurance_webapi.Models;

namespace Insurance_webapi.Repo
{
    public class AuthRepository : IAuthRepository
    {
        private readonly ApplicationDbContext _context;

        public AuthRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task RegisterAsync(UserRegistrationRequest model)
        {
            var user = new User
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                Role = model.Role,
                Address = model.Address,
                Pincode = model.Pincode,
                City = model.City,
                Password = BCrypt.Net.BCrypt.HashPassword(model.Password)
                // Use BCrypt for password hashing

            };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }
    }
}