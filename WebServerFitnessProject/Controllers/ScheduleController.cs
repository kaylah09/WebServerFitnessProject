using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebServerFitnessProject.Models;

namespace WebServerFitnessProject.Controllers
{
    public class ScheduleController : Controller
    {
        private readonly DatabaseContext _context;

        public ScheduleController(DatabaseContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Calendar()
        {
            return View();
        }

        public IActionResult TodoList()
        {
            ViewBag.WorkoutCategories = new SelectList(
                _context.WorkoutCategories.ToList(),
                "WorkoutCategoryId",
                "Name");

            var workouts = _context.ScheduledWorkouts
                .Include(w => w.WorkoutCategory)
                .OrderBy(w => w.ScheduledDate)
                .ToList();

            return View(workouts);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddTask(int workoutCategoryId, DateTime scheduledDate)
        {
            if (scheduledDate == default ||
                !_context.WorkoutCategories.Any(w =>
                    w.WorkoutCategoryId == workoutCategoryId))
            {
                return RedirectToAction("TodoList");
            }

            var workout = new ScheduledWorkout
            {
                WorkoutCategoryId = workoutCategoryId,
                ScheduledDate = scheduledDate,
                IsCompleted = false
            };

            _context.ScheduledWorkouts.Add(workout);
            _context.SaveChanges();

            return RedirectToAction("TodoList");
        }
    }
}