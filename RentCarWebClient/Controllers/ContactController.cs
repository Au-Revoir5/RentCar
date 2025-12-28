using Microsoft.AspNetCore.Mvc;

namespace RentCarWebClient.Controllers
{
    public class ContactController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            ViewData["Title"] = "Kontak Kami";
            ViewData["HeaderTitle"] = "Kontak Kami";
            return View();
        }

        [HttpPost]
        public IActionResult Send()
        {
            TempData["Success"] = true;
            return RedirectToAction(nameof(Index));
        }
    }

}
