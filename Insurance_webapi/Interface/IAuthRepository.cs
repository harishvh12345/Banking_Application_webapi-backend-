
using Microsoft.AspNetCore.Mvc;

using Insurance_webapi.Models;
 
namespace Insurance_webapi.Interface

{

    public interface IAuthRepository

    {

        Task RegisterAsync(UserRegistrationRequest model);

    }

}

