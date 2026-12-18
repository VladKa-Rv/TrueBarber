using Microsoft.AspNetCore.Identity;
using TrueBarber.DTOs;
using TrueBarber.Models;

namespace TrueBarber.Interfaces
{
    public interface IAuthService
    {
        Task<IdentityResult> RegisterAsync(RegistrationDto registrationDto);
        Task<User> Login();
        Task<User> GetUserByEmail(UpdateUserDto dto);
        Task<User> GetUserById(UpdateUserDto dto);
        Task<IdentityResult?>UpdateUser(UpdateUserDto dto);
        Task<User> DeleteUser();
        Task<List<ViewUserDto>> GetAllUsers();
        Task<SignInResult?> Login(LoginDTO loginDto);

    }
}
