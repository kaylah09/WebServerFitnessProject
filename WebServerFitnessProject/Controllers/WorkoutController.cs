using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebServerFitnessProject.Models;

namespace WebServerFitnessProject.Controllers
{
    public class WorkoutController : Controller
    {
        private DatabaseContext context;

        public WorkoutController(DatabaseContext ctx)
        {
            context = ctx;
        }
    
        public IActionResult WorkoutRoutines()
        {
            var routines = context.ExerciseRoutines
                .Include(e => e.Exercise)
                .Include(e => e.WorkoutCategory)
                .ToList();
            return View(routines);
        }
    }
}
