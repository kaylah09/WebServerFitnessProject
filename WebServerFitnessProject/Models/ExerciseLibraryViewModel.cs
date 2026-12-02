namespace WebServerFitnessProject.Models
{
    public class ExerciseLibraryViewModel
    {
         public List<Exercise> Exercises { get; set; } = new List<Exercise>();
        public List<MuscleGroup> MuscleGroups { get; set; } = new();
        public int selectedMuscleGroup { get; set; } 
        public string CheckActiveCategory(int musclegroup)
        {
            return selectedMuscleGroup == musclegroup ? "active" : "";
        }
    }
}
