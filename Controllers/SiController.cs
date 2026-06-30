using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    public class SiController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
