using System.ComponentModel.DataAnnotations;

namespace RentCar.Api.Models;

public class MsCar
{
    [Key]
    public Guid CarId { get; set; }

    [Required, MaxLength(200)]
    public string Name { get; set; } = null!;

    [Required, MaxLength(100)]
    public string Model { get; set; } = null!;

    public int Year { get; set; }

    [Required, MaxLength(50)]
    public string LicensePlate { get; set; } = null!;

    public decimal PricePerDay { get; set; }

    public bool Status { get; set; }

    [MaxLength(100)]
    public string Transmission { get; set; } = null!;

    public int NumberOfCarSeats { get; set; }

    public ICollection<MsCarImage> Images { get; set; } = new List<MsCarImage>();
    public ICollection<TrRental> Rentals { get; set; } = new List<TrRental>();
    public ICollection<TrMaintenance> Maintenances { get; set; } = new List<TrMaintenance>();
}
