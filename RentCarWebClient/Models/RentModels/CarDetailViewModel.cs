public class CarDetailViewModel
{
    public Guid CarId { get; set; }

    public string Name { get; set; } = "";
    public string Type { get; set; } = "";
    public string Transmission { get; set; } = "";

    public int PassengerCount { get; set; }
    public decimal PricePerDay { get; set; }

    public List<string> ImageUrls { get; set; } = new();
}
