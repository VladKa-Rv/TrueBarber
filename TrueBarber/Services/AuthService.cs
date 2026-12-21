using Microsoft.AspNetCore.Identity;
using TrueBarber.Interfaces;
using TrueBarber.Models;
using Microsoft.EntityFrameworkCore;
using TrueBarber.DTOs.AccountDTOs;
using TrueBarber.DTOs.UserDTOs;

namespace TrueBarber.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager; 
        public AuthService(UserManager<User> userManager, SignInManager<User> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public Task<User> DeleteUser()
        {
            throw new NotImplementedException();
        }

        public async Task<List<ViewUserDto>> GetAllUsers()
        {
            var users = await _userManager.Users
                 .Select(u => new ViewUserDto
                 {
                     FirstName = u.FirstName,
                     LastName = u.LastName,
                     Email = u.Email,
                     PhoneNumber = u.PhoneNumber,
                     CreatedAt = DateOnly.FromDateTime(u.CreatedAt),
                     Id = u.Id,
                 })
                 .ToListAsync();
            return users;
        }

        public Task<User> GetUserByEmail(UpdateUserDto dto)
        {
            throw new NotImplementedException();
        }

        public Task<User> GetUserById(UpdateUserDto dto)
        {
            throw new NotImplementedException();
        }

        public async Task<IdentityResult> RegisterAsync(RegistrationDto registrationDto)
        {
            var user = new User
            {
                FirstName = registrationDto.FirstName,
                LastName = registrationDto.LastName,
                Email = registrationDto.Email,
                UserName = registrationDto.Email,
                PhoneNumber = registrationDto.PhoneNumber
            };
            return await _userManager.CreateAsync(user, registrationDto.Password);
        }

        public async Task<IdentityResult?> UpdateUser(string userId, UpdateUserDto dto)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return IdentityResult.Failed(new IdentityError { Description = "User not found." });
            }
            user.FirstName = dto.FirstName;
            user.LastName = dto.LastName;

            return await _userManager.UpdateAsync(user);
        }

        public async Task<SignInResult> Login(LoginDTO loginDto)
        {
            var user = await _userManager.FindByEmailAsync(loginDto.Email);

            if (user == null || !user.IsActive)
            {
                return SignInResult.Failed;
            }
            var result = await _signInManager.PasswordSignInAsync(
                user,
                loginDto.Password,
                isPersistent: loginDto.RememberMe,
                lockoutOnFailure: true
                );
           
            return result;
        }

        public async Task Logout()
        {
             await _signInManager.SignOutAsync();
        }

        public async Task<IdentityResult> RestorePasswrod(RestorePasswordDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
            {
                return IdentityResult.Failed(new IdentityError { Description = "User not found." });
            }
            await _userManager.RemovePasswordAsync(user);
            await _userManager.AddPasswordAsync(user, dto.NewPassword);

            return IdentityResult.Success;
        }
    }
}   
