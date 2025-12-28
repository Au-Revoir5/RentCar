using Microsoft.AspNetCore.Mvc;
using RentCarWebClient.Models;

public class CartController : Controller
{
    private readonly HttpClient _httpClient;

    public CartController(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("RentCarApi");
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var userIdStr = HttpContext.Session.GetString("UserId");
        if (string.IsNullOrEmpty(userIdStr))
            return RedirectToAction("Login", "Account");

        var customerId = Guid.Parse(userIdStr);

        var items = await _httpClient
            .GetFromJsonAsync<List<CartItemViewModel>>(
                $"api/cart/{customerId}"
            );

        return View(
            "~/Views/Transaction/Cart.cshtml",
            new CartViewModel
            {
                Items = items ?? new()
            }
        );
    }

    [HttpPost]
    public async Task<IActionResult> Remove(Guid rentalId)
    {
        var userIdStr = HttpContext.Session.GetString("UserId");
        if (string.IsNullOrEmpty(userIdStr))
            return RedirectToAction("Login", "Account");

        var customerId = Guid.Parse(userIdStr);

        await _httpClient.DeleteAsync(
            $"api/cart/{customerId}/{rentalId}"
        );

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Pay(Guid rentalId)
    {
        return RedirectToAction(
            "Index",
            "Payment",
            new { rentalId }
        );
    }
}
