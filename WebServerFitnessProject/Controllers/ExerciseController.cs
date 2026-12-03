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

        public IActionResult ExerciseLibrary(int id = 0)
        {
            List<Exercise> exercises;

            if (id == 0)
            {
                exercises = context.Exercises
                    .Include(e => e.MuscleGroup)
                    .OrderBy(e => e.ExerciseId)
                    .ToList();
            }
            else
            {
                exercises = context.Exercises
                    .Include(e => e.MuscleGroup)
                    .Where(e => e.MuscleGroupId == id)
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