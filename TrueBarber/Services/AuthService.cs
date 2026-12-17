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

        public async Task<List<ViewUserDto>> GetAllUsers()
        {
           var users = await _userManager.Users
                .Select(u => new ViewUserDto
                {
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Email = u.Email,
                    PhoneNumber = u.PhoneNumber,
                    CreatedAt = u.CreatedAt,
                    Password = u.PasswordHash,
                    Id = u.Id,
                })
                .ToListAsync();
            return users;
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


        public async Task<IdentityResult> Registration(RegistrationDto registrationDto)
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

        public Task<User> UpdateUser()
        {
            throw new NotImplementedException();
        }
    }
}
