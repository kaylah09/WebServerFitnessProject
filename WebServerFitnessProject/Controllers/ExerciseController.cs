
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebServerFitnessProject.Models;

namespace WebServerFitnessProject.Controllers
{
    public class ExerciseController : Controller
    {
        private readonly DatabaseContext context;
        {
            private DatabaseContext context;

        public ExerciseController(DatabaseContext ctx)
        {
            context = ctx;
        }

        public IActionResult ExerciseLibrary(int id = 0)

            if (id == "All")
            List<Exercise> exercises;
            if (id == "All")
            {
                    .OrderBy(e => e.Name).ToList();
            }
        }

            else
            {
                    .Where(e => e.MuscleGroup.Name == id)
                    .OrderBy(e => e.Name).ToList();
                    .Where (e => e.MuscleGroup.Name == id)

            var model = new ExerciseLibraryViewModel
            {
                Exercises = exercises,
                MuscleGroups = context.MuscleGroups
                    .OrderBy(m => m.Name)
                    .ToList(),
                selectedMuscleGroup = id
            };

            return View(model);
            MuscleGroups = MuscleGroups,
            selectedMuscleGroup = id
        }
    }
}