using Microsoft.AspNetCore.Mvc;

namespace Movie_Site.Controllers
{
    public class HelpController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
