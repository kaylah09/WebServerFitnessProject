namespace WebServerFitnessProject.Models
{
    public class Exercise
    {
        public int ExerciseId { get; set; } // Primary key
        public string Name { get; set; } = string.Empty;

        public int MuscleGroupId { get; set; } // Foreign key to MuscleGroup

        public string Description { get; set; } = string.Empty;

        public string Equipment { get; set; } = string.Empty;

        public string DifficultyLevel { get; set; } = string.Empty;
        public MuscleGroup MuscleGroup { get; set; } = null!; // Navigation property to the related MuscleGroup
    }
}
