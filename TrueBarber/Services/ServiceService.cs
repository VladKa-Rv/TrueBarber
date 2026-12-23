using Microsoft.EntityFrameworkCore;
using TrueBarber.Data;
using TrueBarber.DTOs.ServiceDto;
using TrueBarber.Interfaces;
using TrueBarber.Models;

namespace TrueBarber.Services
{
    public class ServiceService : IServiceService
    {
        private readonly AppDbContext _context;

        public ServiceService(AppDbContext context)
        {
         _context = context;   
        }
        public async Task<Service?> CreateService(CreateServiceDto serviceDto, int barbershopId, string userId)
        {
            var barbersop = await _context.Barbershops.AnyAsync(b => b.Id == barbershopId &&  b.OwnerId == userId);
            if (barbersop == false)
            {
                return null;
            }

            var service = new Service{
                Name = serviceDto.Name,
                BarbershopId = barbershopId,
                Price = serviceDto.Price,
                Description = serviceDto.Description,
                DurationMinutes = serviceDto.DurationMinutes,
            };

            _context.Services.Add(service);
            await _context.SaveChangesAsync();
            return service;
        }

        public Task<Service> DeleteService()
        {
            throw new NotImplementedException();
        }

        public Task<Service> GetService()
        {
            throw new NotImplementedException();
        }

        public Task<List<Service>> GetServices()
        {
            throw new NotImplementedException();
        }

        public Task<Service> UpdateService()
        {
            throw new NotImplementedException();
        }
    }
}
