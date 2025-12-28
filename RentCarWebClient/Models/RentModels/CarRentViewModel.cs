namespace RentCarWebClient.Models;

public class CarRentViewModel
{
    public Guid CarId { get; set; }

    public string Type { get; set; } = "";
    public string Name { get; set; } = "";
    public string Transmission { get; set; } = "";
    public int PassengerCount { get; set; }

    public string CustomerName { get; set; } = "";
    public string CustomerEmail { get; set; } = "";

    public DateTime RentalDate { get; set; }
    public DateTime ReturnDate { get; set; }

    public decimal PricePerDay { get; set; }
    public decimal TotalPrice { get; set; }

    public List<string> ImageUrls { get; set; } = new();
}
