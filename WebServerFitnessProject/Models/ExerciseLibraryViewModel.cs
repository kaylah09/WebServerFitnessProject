namespace WebServerFitnessProject.Models
{
    public class ExerciseLibraryViewModel
    {
         public List<Exercise> Exercises { get; set; } = new List<Exercise>();
        public List<MuscleGroup> MuscleGroups { get; set; } = new();
        public string selectedMuscleGroup { get; set; } = "All";
   
    }
}
