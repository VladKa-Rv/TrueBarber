using TrueBarber.DTOs.ServiceDto;
using TrueBarber.Models;

namespace TrueBarber.Interfaces
{
    public interface IServiceService
    {
        public Task<Service?> CreateService(CreateServiceDto serviceDto, int barbershopId, string userId );

        public Task<Service> UpdateService();

        public Task<Service> DeleteService();

        public Task<List<Service>> GetServices();

        public Task<Service> GetService();
    }
}
