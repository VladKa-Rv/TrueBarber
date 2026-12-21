using System.ComponentModel.DataAnnotations;

namespace TrueBarber.DTOs.UserDTOs
{
    public class UpdateUserDto
    {
        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;
        
    }
}
