using Microsoft.AspNetCore.Mvc;

namespace Movie_Site.Controllers
{
    public class ContactController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SendMessage(string name, string email, string message)
        {
            Console.WriteLine($"Name: {name}, Email: {email}, Message: {message}");

            ViewBag.Message = "Your message has been sent successfully. We will get back to you soon!";
            return View("Index");
        }
    }
}
