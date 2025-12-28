using System.ComponentModel.DataAnnotations;

namespace RentCarWebClient.Models;

public class RegisterViewModel
{
    [Required]
    public string Name { get; set; } = null!;

    [Required, EmailAddress]
    public string Email { get; set; } = null!;

    [Required]
    public string Password { get; set; } = null!;

    [Required, Compare("Password")]
    public string ConfirmPassword { get; set; } = null!;

    [Required]
    public string PhoneNumber { get; set; } = null!;

    [Required]
    public string Address { get; set; } = null!;

    [Required]
    public string DriverLicenseNumber { get; set; } = "SIM123";
}
