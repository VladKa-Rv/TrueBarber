using System.ComponentModel.DataAnnotations;

namespace TrueBarber.DTOs.Barbershop
{
    public class BarbershopRegistrationDTO
    {
        [Required]
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }

        [Required]
        public string Address { get; set; } = string.Empty;

        [Required]
        public string Phone { get; set; } = string.Empty;

        [EmailAddress]
        [Required(ErrorMessage = "Email is required.")]
        public string? Email { get; set; } = string.Empty;

        public string? LogoUrl { get; set; } = string.Empty;
        [Required]
        public string OwnerId { get; set; } = string.Empty;
    }
}
