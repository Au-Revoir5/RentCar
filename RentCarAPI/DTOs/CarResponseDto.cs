namespace RentCar.Api.DTOs;
public class CarResponseDto
{
    public Guid CarId { get; set; }
    public string Name { get; set; } = null!;
    public int Year { get; set; }
    public decimal PricePerDay { get; set; }
    public string ImageUrl { get; set; } = null!;
    public bool IsAvailable { get; set; }
}
