using TrueBarber.Models;

namespace TrueBarber.DTOs.ServiceDto
{
    public class ViewServicesDto
    {
        public int Id { get; set; }

        public int BarbershopId { get; set; }

        public Barbershop Barbershop { get; set; } = null!;

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public int DurationMinutes { get; set; }

        public decimal Price { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }
    }
}
