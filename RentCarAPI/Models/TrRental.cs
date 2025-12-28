using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RentCar.Api.Models;

public class TrRental
{
    [Key]
    public Guid RentalId { get; set; }

    public DateTime RentalDate { get; set; }
    public DateTime ReturnDate { get; set; }

    public decimal TotalPrice { get; set; }

    public bool PaymentStatus { get; set; }

    [ForeignKey(nameof(Customer))]
    public Guid CustomerId { get; set; }
    public MsCustomer Customer { get; set; } = null!;

    [ForeignKey(nameof(Car))]
    public Guid CarId { get; set; }
    public MsCar Car { get; set; } = null!;

    public TrPayment? Payment { get; set; }
}
