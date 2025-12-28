using Microsoft.AspNetCore.Mvc;
using RentCarWebClient.Models;
using System.Net.Http.Json;

public class PaymentController : Controller
{
    private readonly HttpClient _httpClient;

    public PaymentController(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("RentCarApi");
    }

    [HttpGet]
    public async Task<IActionResult> Index(Guid rentalId)
    {
        var userId = HttpContext.Session.GetString("UserId");
        if (string.IsNullOrEmpty(userId))
            return RedirectToAction("Login", "Account");

        var item = await _httpClient
            .GetFromJsonAsync<CartItemViewModel>(
                $"api/payments/item/{rentalId}"
            );

        if (item == null)
            return NotFound();

        return View(
            "~/Views/Transaction/Payment.cshtml",
            item
        );
    }

    [HttpPost]
    public async Task<IActionResult> Confirm(Guid rentalId, string paymentMethod)
    {
        if (string.IsNullOrEmpty(paymentMethod))
            return BadRequest("Payment method is required");

        var response = await _httpClient.PostAsJsonAsync(
            $"api/payments/confirm/{rentalId}",
            new { paymentMethod }
        );

        if (!response.IsSuccessStatusCode)
            return BadRequest("Payment failed");

        return RedirectToAction("Index", "Home");
    }

}
