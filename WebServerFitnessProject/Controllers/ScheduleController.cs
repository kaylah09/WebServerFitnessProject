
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

        // Display the monthly workout calendar
        public IActionResult Calendar(int? year, int? month,
                                      DateTime? selectedDate)
        {
            var today = DateTime.Today;

            int currentYear = year ?? today.Year;
            int currentMonth = month ?? today.Month;

            if (currentYear < 2 || currentYear > 9998 ||
                currentMonth < 1 || currentMonth > 12)
            {
                currentYear = today.Year;
                currentMonth = today.Month;
            }

            var firstDay = new DateTime(
                currentYear, currentMonth, 1);

            var nextMonth = firstDay.AddMonths(1);

            var workouts = _context.ScheduledWorkouts
                .Where(w => w.ScheduledDate >= firstDay &&
                            w.ScheduledDate < nextMonth)
                .OrderBy(w => w.ScheduledDate)
                .ToList();

            var activeDate = selectedDate ??
                (currentYear == today.Year &&
                 currentMonth == today.Month
                    ? today
                    : firstDay);

            if (activeDate.Year != currentYear ||
                activeDate.Month != currentMonth)
            {
                activeDate = firstDay;
            }

            ViewBag.CurrentMonth = firstDay;
            ViewBag.PreviousMonth = firstDay.AddMonths(-1);
            ViewBag.NextMonth = nextMonth;
            ViewBag.SelectedDate = activeDate.Date;
            ViewBag.Today = today;

            return View(workouts);
        }

        // Display workout tasks and filter by status
        public IActionResult TodoList(string filter = "All")
        {
            var workouts = _context.ScheduledWorkouts
                .OrderBy(w => w.ScheduledDate)
                .ToList();

            ViewBag.TotalTasks = workouts.Count;
            ViewBag.CompletedTasks =
                workouts.Count(w => w.IsCompleted);
            ViewBag.PendingTasks =
                workouts.Count(w => !w.IsCompleted);

            ViewBag.Progress = workouts.Count == 0
                ? 0
                : ViewBag.CompletedTasks * 100 / workouts.Count;

            if (filter == "Pending")
            {
                workouts = workouts
                    .Where(w => !w.IsCompleted)
                    .ToList();
            }
            else if (filter == "Completed")
            {
                workouts = workouts
                    .Where(w => w.IsCompleted)
                    .ToList();
            }
            else
            {
                filter = "All";
            }

            ViewBag.CurrentFilter = filter;

            return View(workouts);
        }

        // Add a new workout task
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddTask(string title,
                                     DateTime scheduledDate)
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
        public IActionResult CompleteTask(int id,
                                          string filter = "All")
        {
            var workout = _context.ScheduledWorkouts.Find(id);

            if (workout != null)
            {
                workout.IsCompleted = !workout.IsCompleted;
                _context.SaveChanges();
            }

            return RedirectToAction("TodoList", new { filter });
        }

        // Edit an existing workout task
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditTask(int id, string title,
                                      DateTime scheduledDate,
                                      string filter = "All")
        {
            if (string.IsNullOrWhiteSpace(title) ||
                scheduledDate == default)
            {
                return RedirectToAction("TodoList", new { filter });
            }

            var workout = _context.ScheduledWorkouts.Find(id);

            if (workout != null)
            {
                workout.Title = title.Trim();
                workout.ScheduledDate = scheduledDate;

                _context.SaveChanges();
            }

            return RedirectToAction("TodoList", new { filter });
        }

        // Delete a workout task
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteTask(int id,
                                        string filter = "All")
        {
            var workout = _context.ScheduledWorkouts.Find(id);

            if (workout != null)
            {
                _context.ScheduledWorkouts.Remove(workout);
                _context.SaveChanges();
            }

            return RedirectToAction("TodoList", new { filter });
        }
    }
}
