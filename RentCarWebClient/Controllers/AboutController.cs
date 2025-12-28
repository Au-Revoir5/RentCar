using Microsoft.AspNetCore.Mvc;

namespace RentCarWebClient.Controllers
{
    public class AboutController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            ViewData["Title"] = "Tentang Kami";
            return View();
        }
    }
}
