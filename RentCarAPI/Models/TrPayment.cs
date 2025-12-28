using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RentCar.Api.Models;

public class TrPayment
{
    [Key]
    public Guid PaymentId { get; set; }

    public DateTime PaymentDate { get; set; }

    public decimal Amount { get; set; }

    [MaxLength(100)]
    public string PaymentMethod { get; set; } = null!;

    [ForeignKey(nameof(Rental))]
    public Guid RentalId { get; set; }
    public TrRental Rental { get; set; } = null!;
}
