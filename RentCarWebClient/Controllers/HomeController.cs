using Microsoft.AspNetCore.Mvc;
using RentCarWebClient.Models;
using System.Diagnostics;
using System.Net.Http.Json;

namespace RentCarWebClient.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly HttpClient _httpClient;

        public HomeController(
            ILogger<HomeController> logger,
            IHttpClientFactory httpClientFactory)
        {
            _logger = logger;
            _httpClient = httpClientFactory.CreateClient("RentCarApi");
        }

        public async Task<IActionResult> Index(
            int? year,
            DateTime? pickupDate,
            DateTime? returnDate,
            int page = 1,
            string sort = "price_asc")
        {
            var carsUrl = $"api/cars?page={page}&sort={sort}";

            if (year.HasValue)
                carsUrl += $"&year={year}";

            if (pickupDate.HasValue)
                carsUrl += $"&pickupDate={pickupDate:yyyy-MM-dd}";

            if (returnDate.HasValue)
                carsUrl += $"&returnDate={returnDate:yyyy-MM-dd}";

            var result = await _httpClient
                .GetFromJsonAsync<PagedResult<CarViewModel>>(carsUrl);

            var years = await _httpClient
                .GetFromJsonAsync<List<int>>("api/cars/years");

            var vm = new CarListViewModel
            {
                Cars = result?.Data ?? new(),
                Page = result?.Page ?? page,
                PageSize = result?.PageSize ?? 6,
                TotalPages = result?.TotalPages ?? 1,
                TotalCount = result?.TotalCount ?? 0,
                Year = year,
                Sort = sort,
                PickupDate = pickupDate,
                ReturnDate = returnDate,
                Years = years ?? new(),
                CartCount = 0
            };

            var userIdStr = HttpContext.Session.GetString("UserId");

            if (!string.IsNullOrEmpty(userIdStr))
            {
                var userId = Guid.Parse(userIdStr);

                vm.CartCount = await _httpClient
                    .GetFromJsonAsync<int>($"api/rentals/cart-count/{userId}");
            }

            return View(vm);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
