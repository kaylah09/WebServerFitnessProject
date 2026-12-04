using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebServerFitnessProject.Models;

namespace WebServerFitnessProject.Controllers
{
    public class ExerciseController : Controller
    {
        private readonly DatabaseContext context;

        public ExerciseController(DatabaseContext ctx)
        {
            context = ctx;
        }

        public IActionResult ExerciseLibrary(string id = "All")
        {
            List<Exercise> exercises;

            if (id == "All")
            {
                exercises = context.Exercises
                    .Include(e => e.MuscleGroup)
                    .OrderBy(e => e.Name)
                    .ToList();
            }
            else
            {
                exercises = context.Exercises
                    .Include(e => e.MuscleGroup)
                    .Where(e => e.MuscleGroup.Name == id)
                    .OrderBy(e => e.Name)
                    .ToList();
            }

            var model = new ExerciseLibraryViewModel
            {
                Exercises = exercises,
                MuscleGroups = context.MuscleGroups
                    .OrderBy(m => m.Name)
                    .ToList(),

                selectedMuscleGroup = id
            };

            return View(model);
        }
    }
}