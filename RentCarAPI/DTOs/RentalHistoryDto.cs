namespace RentCar.Api.DTOs
{
    public class RentalHistoryDto
    {
        public Guid RentalId { get; set; }

        public DateTime PickupDate { get; set; }
        public DateTime ReturnDate { get; set; }

        public string CarName { get; set; } = "";

        public decimal PricePerDay { get; set; }
        public int Days { get; set; }

        public decimal TotalPrice { get; set; }

        public bool IsPaid { get; set; }
    }
}
