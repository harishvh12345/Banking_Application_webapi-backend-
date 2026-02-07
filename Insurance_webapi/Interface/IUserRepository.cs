using Insurance_webapi.Models;

namespace Insurance_webapi.Interface

{

    public interface IUserRepository

    {

        Task<User?> GetUser(string email);

        Task<User?> GetUser(int userId);

        Task<bool> HasAnyUserAsync(string email);

    }

}

 