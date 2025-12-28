using System.ComponentModel.DataAnnotations;

namespace RentCar.Api.Models;

public class MsEmployee
{
    [Key]
    public Guid EmployeeId { get; set; }

    [Required, MaxLength(200)]
    public string Name { get; set; } = null!;

    [MaxLength(100)]
    public string Position { get; set; } = null!;

    [MaxLength(100)]
    public string Email { get; set; } = null!;

    [MaxLength(50)]
    public string PhoneNumber { get; set; } = null!;

    public ICollection<TrMaintenance> Maintenances { get; set; } = new List<TrMaintenance>();
}
