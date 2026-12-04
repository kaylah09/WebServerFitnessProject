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

        public IActionResult ExerciseLibrary(string id = "All", string difficulty = "All", string search = "")
        {
            List<Exercise> exercises;


            IQueryable<Exercise> query = context.Exercises.Include(e => e.MuscleGroup);

            if (id != "All")
            {
                query = query.Where(e => e.MuscleGroup.Name == id);
            }
            
            if (difficulty != "All")
            {
                query = query.Where(e => e.DifficultyLevel == difficulty);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(e => e.Name.Contains(search.Trim()));
            }
                

            var model = new ExerciseLibraryViewModel
            {
                Exercises = query.OrderBy(e => e.Name).ToList(),
                MuscleGroups = context.MuscleGroups
                    .OrderBy(m => m.Name)
                    .ToList(),

                selectedMuscleGroup = id,
                selectedDifficulty = difficulty,
                searchName = search
            };

            return View(model);
        }
    }
}