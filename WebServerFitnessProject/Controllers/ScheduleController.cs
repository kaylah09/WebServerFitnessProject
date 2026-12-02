using Microsoft.AspNetCore.Mvc;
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
            var workouts = _context.ScheduledWorkouts
                .OrderBy(w => w.ScheduledDate)
                .ToList();

            return View(workouts);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddTask(string title, DateTime scheduledDate)
        {
            if (string.IsNullOrWhiteSpace(title) ||
                scheduledDate == default)
            {
                return RedirectToAction("TodoList");
            }

            var workout = new ScheduledWorkout
            {
                Title = title.Trim(),
                ScheduledDate = scheduledDate,
                IsCompleted = false
            };

            _context.ScheduledWorkouts.Add(workout);
            _context.SaveChanges();

            return RedirectToAction("TodoList");
        }

        // Mark a workout as completed or pending
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CompleteTask(int id)
        {
            var workout = _context.ScheduledWorkouts.Find(id);

            if (workout != null)
            {
                workout.IsCompleted = !workout.IsCompleted;
                _context.SaveChanges();
            }

            return RedirectToAction("TodoList");
        }
    }
}