using System.ComponentModel.DataAnnotations;

namespace RentCar.Api.DTOs;

public class RegisterRequest
{
    [Required, MaxLength(200)]
    public string Name { get; set; } = null!;

    [Required, EmailAddress, MaxLength(100)]
    public string Email { get; set; } = null!;

    [Required, MaxLength(50)]
    public string PhoneNumber { get; set; } = null!;

    [Required, MaxLength(500)]
    public string Address { get; set; } = null!;

    [MaxLength(100)]
    public string DriverLicenseNumber { get; set; } = null!;

    [Required, MinLength(6)]
    public string Password { get; set; } = null!;
}
