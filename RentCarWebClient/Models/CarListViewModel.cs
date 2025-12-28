namespace RentCarWebClient.Models;

public class CarListViewModel
{
    public List<CarViewModel> Cars { get; set; } = new();
    public int Page { get; set; }
    public int TotalPages { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int? Year { get; set; }
    public string Sort { get; set; } = "price_asc";
    public DateTime? PickupDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    public List<int> Years { get; set; } = new();
    public int CartCount { get; set; }

}
