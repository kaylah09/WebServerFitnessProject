using Microsoft.AspNetCore.Mvc;

namespace WebServerFitnessProject.Controllers
{
    public class ScheduleController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
