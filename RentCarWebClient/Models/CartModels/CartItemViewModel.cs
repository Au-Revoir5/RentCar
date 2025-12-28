namespace RentCarWebClient.Models;
public class CartItemViewModel
{
    public Guid RentalId { get; set; }
    public Guid CarId { get; set; }

    public string CarName { get; set; } = "";
    public string ImageUrl { get; set; } = "";

    public DateTime PickupDate { get; set; }
    public DateTime ReturnDate { get; set; }

    public int Days { get; set; }
    public decimal PricePerDay { get; set; }
    public decimal TotalPrice { get; set; }
}
