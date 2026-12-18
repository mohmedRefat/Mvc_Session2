using Microsoft.AspNetCore.Mvc;

namespace GymApp.Controllers
{
    public class MiddlewareController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
