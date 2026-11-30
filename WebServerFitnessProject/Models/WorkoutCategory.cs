namespace WebServerFitnessProject.Models
{
    public class WorkoutCategory
    {
        public int WorkoutCategoryId { get; set; } // Primary key
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public ICollection<ExerciseRoutine> ExerciseRoutines { get; set; } = new List<ExerciseRoutine>(); // Navigation property to related ExerciseRoutines
    }
}
