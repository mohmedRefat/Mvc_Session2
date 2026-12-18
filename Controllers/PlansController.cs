using Microsoft.AspNetCore.Mvc;
using GymApp.Models;

namespace GymApp.Controllers
{
    public class PlansController : Controller
    {
        private static List<Plan> _plans = new List<Plan>()
        {
            new Plan() { Id = 1, Name = "Monthly", Price = 500 },
            new Plan() { Id = 2, Name = "3 Months", Price = 1300 },
            new Plan() { Id = 3, Name = "Yearly", Price = 4500 },
        };

        [HttpGet]
        public ViewResult Index(decimal? maxPrice)
        {
            if (maxPrice != null)
            {
                var filtered = _plans.Where(p => p.Price <= maxPrice).ToList();
                return View(filtered);
            }

            return View(_plans);
        }

        [HttpGet]
        public JsonResult GetPlans()
        {
            return new JsonResult(_plans);
        }

        [HttpGet]
        public IActionResult GetPlanById(int id)
        {
            var plan = _plans.FirstOrDefault(p => p.Id == id);

            if (plan == null)
                return NotFound();

            return Json(plan);
        }

        [HttpGet]
        public FileContentResult DownloadFile()
        {
            var bytes = System.IO.File.ReadAllBytes("wwwroot/files/notes.txt");
            return new FileContentResult(bytes, "text/plain");
        }

        [HttpGet]
        public RedirectResult RedirectToUrl()
        {
            return Redirect("https://www.google.com");
        }

        [HttpGet]
        public RedirectToActionResult RedirectToIndex()
        {
            return RedirectToAction("Index", "Plans", null);
        }

        [HttpGet]
        public ContentResult Hello()
        {
            return Content("Hello from Gym");
        }

        public IActionResult Test(int id)
        {
            if (id == 1)
                return View("Index", _plans);
            else if (id == 2)
                return Json(_plans[0]);
            else if (id == 3)
                return Redirect("https://www.facebook.com");
            else
                return BadRequest();
        }
    }
}
