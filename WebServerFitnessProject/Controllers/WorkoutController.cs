using Microsoft.AspNetCore.Mvc;

namespace WebServerFitnessProject.Controllers
{
    public class WorkoutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
