using Microsoft.AspNetCore.Identity;
using TrueBarber.DTOs;
using TrueBarber.Models;

namespace TrueBarber.Interfaces
{
    public interface IAuthService
    {
        Task<IdentityResult> Registration(RegistrationDto registrationDto);
        Task<User> Login();
        Task<User> GetUserByEmail();
        Task<User> GetUserById();
        Task<User> UpdateUser();
        Task<User> DeleteUser();
        Task<List<ViewUserDto>> GetAllUsers();

    }
}
