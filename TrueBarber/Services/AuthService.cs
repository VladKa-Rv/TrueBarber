using Microsoft.AspNetCore.Identity;
using TrueBarber.Models;

namespace TrueBarber.Services
{
    public class AuthService
    {
        private readonly UserManager<User> _userManager;

        public AuthService(UserManager<User> userManager)
        {
            _userManager = userManager;
        }



    }
}
