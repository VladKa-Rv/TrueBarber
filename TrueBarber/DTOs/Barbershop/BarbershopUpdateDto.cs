using System.ComponentModel.DataAnnotations;

namespace TrueBarber.DTOs.Barbershop
{
    public class BarbershopUpdateDto
    {
        public string? Name { get; set; } = null!;
        public string? Description { get; set; } = null!;
        public string? Address { get; set; } = null!;
        [Phone]
        public string? Phone { get; set; } = null!;
        [EmailAddress]
        public string? Email { get; set; } = null!;
    }
}
