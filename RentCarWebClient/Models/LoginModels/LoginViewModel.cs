using System.ComponentModel.DataAnnotations;

namespace RentCar.WebClient.Models.LoginModels;

public class LoginViewModel
{
    [Required, MaxLength(100)]
    public string Email { get; set; } = null!;

    [Required]
    public string Password { get; set; } = null!;
}
