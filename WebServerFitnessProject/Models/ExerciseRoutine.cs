namespace WebServerFitnessProject.Models
{
    public class ExerciseRoutine
    {
        public int ExerciseRoutineId { get; set; } // Primary key
        public int ExerciseId { get; set; } // Foreign key to Exercise
        public int WorkoutCategoryId { get; set; } // Foreign key to WorkoutCategory
        public Exercise Exercise { get; set; } = null!; // Navigation property to the related Exercise
        public WorkoutCategory WorkoutCategory { get; set; } = null!; // Navigation property to the related WorkoutCategory
        public int Sets { get; set; }
        public int Reps { get; set; }

    }
}
