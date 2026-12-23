using System.ComponentModel.DataAnnotations;
using TrueBarber.Models;

namespace TrueBarber.DTOs.ServiceDto
{
    public class CreateServiceDto
    {
        public int Id { get; set; }
        public int BarbershopId { get; set; }

        [Required]
        [MinLength(3, ErrorMessage = "Min Length - 3")]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        [Range(1,200, ErrorMessage = "Time range 1-200")]
        public int DurationMinutes { get; set; }

        [Required]
        public decimal Price { get; set; }
    }
}
