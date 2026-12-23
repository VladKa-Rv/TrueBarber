using TrueBarber.DTOs.Barbershop;
using TrueBarber.Models;

namespace TrueBarber.Interfaces
{
    public interface IBarbershopService
    {
        public Task<Barbershop> CreateBarbershopAsync(BarbershopRegistrationDTO barbershopDto, string userId);
        public Task<List<BarbershopViewDto>> GetAllBarbershopsAsync();
        public Task<List<BarbershopViewDto>> GetBarbershopsByOwnerIdAsync(string ownerId);
        public Task<BarbershopViewDto?> GetBarbershopByIdAsync(int id);
        public Task<Barbershop?> UpdateBarbershopAsync(int id, BarbershopUpdateDto barbershopDto, string userId);
        public Task<bool> UpdateBarbershopStatusAsync(int id, BarbershopStatusDto barbershopStatusDto, string userId);
    }
}
