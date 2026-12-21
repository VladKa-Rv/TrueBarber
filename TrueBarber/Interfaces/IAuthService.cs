using Microsoft.AspNetCore.Identity;
using TrueBarber.DTOs.AccountDTOs;
using TrueBarber.DTOs.UserDTOs;
using TrueBarber.Models;

namespace TrueBarber.Interfaces
{
    public interface IAuthService
    {
        Task<IdentityResult> RegisterAsync(RegistrationDto registrationDto);
        Task<SignInResult> Login(LoginDTO loginDto);
        Task<User> GetUserByEmail(UpdateUserDto dto);
        Task<User> GetUserById(UpdateUserDto dto);
        Task<IdentityResult?>UpdateUser(string userId, UpdateUserDto dto);
        Task<User> DeleteUser();
        Task<List<ViewUserDto>> GetAllUsers();
        Task Logout();
        Task <IdentityResult> RestorePasswrod(RestorePasswordDto dto);
    }
}
