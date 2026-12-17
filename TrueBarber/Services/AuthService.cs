using Microsoft.AspNetCore.Identity;
using TrueBarber.DTOs;
using TrueBarber.Interfaces;
using TrueBarber.Models;
using Microsoft.EntityFrameworkCore;

namespace TrueBarber.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<User> _userManager;

        public AuthService(UserManager<User> userManager)
        {
            _userManager = userManager;
        }

        public Task<User> DeleteUser()
        {
            throw new NotImplementedException();
        }

        public async Task<List<User>> GetAllUsers()
        {
            return await _userManager.Users.ToListAsync();
        }

        public Task<User> GetUserByEmail()
        {
            throw new NotImplementedException();
        }

        public Task<User> GetUserById()
        {
            throw new NotImplementedException();
        }

        public Task<User> Login()
        {
            throw new NotImplementedException();
        }


        public async Task<List<string>> Registration(RegistrationDto registrationDto)
        {
            var user = new User
            {
                FirstName = registrationDto.FirstName,
                LastName = registrationDto.LastName,
                Email = registrationDto.Email,
                UserName = registrationDto.Email,
                PhoneNumber = registrationDto.PhoneNumber
            };
            var result = await _userManager.CreateAsync(user, registrationDto.Password);

            if (!result.Succeeded)
            {
                return result.Errors
                    .Select(e => e.Description)
                    .ToList();
            }

            return new List<string> { "User registered successfully." };





        }

        public Task<User> UpdateUser()
        {
            throw new NotImplementedException();
        }
    }
}
