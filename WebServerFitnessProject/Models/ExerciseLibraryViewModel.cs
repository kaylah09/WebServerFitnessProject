namespace WebServerFitnessProject.Models
{
    public class ExerciseLibraryViewModel
    {
         public List<Exercise> Exercises { get; set; } = new List<Exercise>();
        public List<MuscleGroup> MuscleGroups { get; set; } = new();

        public List<string> Difficulties { get; set; } = new () { "Beginner", "Intermediate", "Advanced" };

        public string selectedMuscleGroup { get; set; } = "All";

        public string selectedDifficulty { get; set; } = "All";

        public string searchName { get; set; } = "";
   
    }
}
