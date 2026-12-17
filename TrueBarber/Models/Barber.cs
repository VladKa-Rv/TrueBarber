
namespace TrueBarber.Models;

public class Barber
{
    public int Id { get; set; }

    public string UserId { get; set; } = null!;
    public User User { get; set; } = null!;

    public int BarbershopId { get; set; }
    public Barbershop Barbershop { get; set; } = null!;

    public string? Description { get; set; }

    public string? PhotoUrl { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

}