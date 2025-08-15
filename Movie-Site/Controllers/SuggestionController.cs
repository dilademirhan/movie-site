using Microsoft.AspNetCore.Mvc;
using Movie_Site.Models;

namespace Movie_Site.Controllers
{
    public class SuggestionController : Controller
    {

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SubmitSuggestion(string movieName, string genre)
        {
            Console.WriteLine($"Önerilen Film: {movieName} - Tür: {genre}");

            ViewBag.Message = "Your suggestion has been submitted! Thank you.";
            return View("Index");
        }
    }
}
