using Microsoft.AspNetCore.Mvc;
using RentCarWebClient.Models;
using System.Net.Http.Json;

public class HistoryController : Controller
{
    private readonly HttpClient _httpClient;

    public HistoryController(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("RentCarApi");
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var userIdStr = HttpContext.Session.GetString("UserId");
        var userName = HttpContext.Session.GetString("UserName");

        if (string.IsNullOrEmpty(userIdStr))
            return RedirectToAction("Login", "Account");

        ViewBag.UserName = userName ?? "User";

        var customerId = Guid.Parse(userIdStr);

        var history = await _httpClient
            .GetFromJsonAsync<List<RentalHistoryViewModel>>(
                $"api/rentals/history/{customerId}"
            );

        return View("~/Views/Transaction/History.cshtml", history ?? new());
    }
}
