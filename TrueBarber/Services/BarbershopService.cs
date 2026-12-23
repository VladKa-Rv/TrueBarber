using TrueBarber.Data;
using TrueBarber.DTOs.Barbershop;
using TrueBarber.Interfaces;
using TrueBarber.Models;
using Microsoft.EntityFrameworkCore;


namespace TrueBarber.Services
{
    public class BarbershopService : IBarbershopService
    {
        private readonly AppDbContext _context;
        public BarbershopService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Barbershop> CreateBarbershopAsync(BarbershopRegistrationDTO barbershopDto, string userId)
        {
            var barbershop = new Barbershop
            {
                Name = barbershopDto.Name,
                Address = barbershopDto.Address,
                Phone = barbershopDto.Phone,
                OwnerId = userId,
                Email = barbershopDto.Email,
                Description = barbershopDto.Description,
                LogoUrl = barbershopDto.LogoUrl,
            };
            _context.Barbershops.Add(barbershop);
            await _context.SaveChangesAsync();
            return barbershop;
        }

        public async Task<List<BarbershopViewDto>> GetAllBarbershopsAsync()
        {
           return await _context.Barbershops
                .Select(b => new BarbershopViewDto
                {
                    Id = b.Id,
                    Name = b.Name,
                    Address = b.Address,
                    Phone = b.Phone,
                    Email = b.Email,
                    LogoUrl = b.LogoUrl,
                    OwnerLastName = b.Owner.LastName,
                    Description = b.Description,
                    OwnerName = b.Owner.FirstName,
                    IsActive = b.IsActive,

                })
                .ToListAsync();
        }

        public async Task<BarbershopViewDto?> GetBarbershopByIdAsync(int id)
        {
            var barbershop = await _context.Barbershops
                .Select(b => new BarbershopViewDto
                {
                    Id = b.Id,
                    Name = b.Name,
                    Address = b.Address,
                    Phone = b.Phone,
                    Email = b.Email,
                    LogoUrl = b.LogoUrl,
                    OwnerLastName = b.Owner.LastName,
                    Description = b.Description,
                    OwnerName = b.Owner.FirstName,
                    IsActive = b.IsActive,
                })
                .FirstOrDefaultAsync(b => b.Id == id);
                

            if (barbershop == null)
            {
                return null;
            }

            return barbershop;
        }

        public async Task<List<BarbershopViewDto>> GetBarbershopsByOwnerIdAsync(string ownerId)
        {
            return await _context.Barbershops
                .Where(b => b.OwnerId == ownerId)
                .Select(b => new BarbershopViewDto
                {
                    Id = b.Id,
                    Name = b.Name,
                    Address = b.Address,
                    Phone = b.Phone,
                    Email = b.Email,
                    LogoUrl = b.LogoUrl,
                    Description = b.Description,
                    OwnerLastName = b.Owner.LastName,
                    OwnerName = b.Owner.FirstName,
                    IsActive = b.IsActive,
                })
                .ToListAsync();
        }

        public async Task<Barbershop?> UpdateBarbershopAsync(int id, BarbershopUpdateDto barbershopDto, string userId)
        {
            var  barbershop = await _context.Barbershops.FirstOrDefaultAsync(b => b.Id == id && b.OwnerId == userId);
            if (barbershop == null)
            {
                return null;
            }
            barbershop.Name = barbershopDto.Name ?? barbershop.Name;
            barbershop.Description = barbershopDto.Description ?? barbershop.Description;
            barbershop.Address = barbershopDto.Address ?? barbershop.Address;
            barbershop.Phone = barbershopDto.Phone ?? barbershop.Phone;
            barbershop.Email = barbershopDto.Email ?? barbershop.Email;

            await _context.SaveChangesAsync();
            return barbershop;
        }
        public async Task<bool> UpdateBarbershopStatusAsync(int id, BarbershopStatusDto barbershopStatusDto, string userId)
        {
            var barbershop = await _context.Barbershops.FirstOrDefaultAsync(b => b.Id == id && b.OwnerId == userId);
            if (barbershop == null)
            {
                return false;
            }
            barbershop.IsActive = barbershopStatusDto.isActive;
            
            await _context.SaveChangesAsync();
            return true;
        }
    }
}

