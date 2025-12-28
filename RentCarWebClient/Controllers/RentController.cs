using Microsoft.AspNetCore.Mvc;
using RentCarWebClient.Models;
using System.Net.Http.Json;

public class RentController : Controller
{
    private readonly HttpClient _httpClient;

    public RentController(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("RentCarApi");
    }

    [HttpGet]
    public async Task<IActionResult> Index(Guid carId, DateTime pickupDate, DateTime returnDate)
    {
        if (returnDate < pickupDate)
            return BadRequest("Tanggal sewa tidak valid");

        var car = await _httpClient.GetFromJsonAsync<CarDetailViewModel>(
            $"api/cars/{carId}"
        );

        if (car == null)
            return NotFound();

        var days = (returnDate.Date - pickupDate.Date).Days + 1;

        var model = new CarRentViewModel
        {
            CarId = car.CarId,
            Name = car.Name,
            Type = car.Type,
            Transmission = car.Transmission,
            PassengerCount = car.PassengerCount,
            PricePerDay = car.PricePerDay,
            ImageUrls = car.ImageUrls,

            RentalDate = pickupDate.Date,
            ReturnDate = returnDate.Date,
            TotalPrice = days * car.PricePerDay,

            CustomerName = HttpContext.Session.GetString("UserName") ?? "",
            CustomerEmail = HttpContext.Session.GetString("UserEmail") ?? ""
        };

        return View("Rent", model);
    }

    [HttpPost]
    public async Task<IActionResult> AddToCart(CarRentViewModel model)
    {
        Console.WriteLine("ADD TO CART HIT");

        Console.WriteLine($"CarId: {model.CarId}");
        Console.WriteLine($"RentalDate: {model.RentalDate}");
        Console.WriteLine($"ReturnDate: {model.ReturnDate}");

        var userId = HttpContext.Session.GetString("UserId");
        if (string.IsNullOrEmpty(userId))
            return RedirectToAction("Login", "Account");

        var request = new
        {
            carId = model.CarId,
            customerId = Guid.Parse(userId),
            rentalDate = model.RentalDate,
            returnDate = model.ReturnDate
        };

        Console.WriteLine("CALLING API /api/rentals");

        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/rentals", request);

            Console.WriteLine($"API STATUS: {response.StatusCode}");

            var body = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"API BODY: {body}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("API CALL FAILED");
            Console.WriteLine(ex.ToString());
            throw;
        }

        return RedirectToAction("Index", "Home");
    }
}
