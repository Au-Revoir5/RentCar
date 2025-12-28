namespace RentCar.Api.DTOs;

public class CreateRentalDto
{
    public Guid CarId { get; set; }
    public Guid CustomerId { get; set; }
    public DateTime RentalDate { get; set; }
    public DateTime ReturnDate { get; set; }
}
