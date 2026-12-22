using System.ComponentModel.DataAnnotations;

public class BarbershopUpdateDto
{
    public string? Name { get; set; }

    public string? Description { get; set; }

    public string? Address { get; set; }

    [Phone]
    public string? Phone { get; set; }

    [EmailAddress]
    public string? Email { get; set; }
}