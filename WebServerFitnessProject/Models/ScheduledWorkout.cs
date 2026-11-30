namespace WebServerFitnessProject.Models
{
    public class ScheduledWorkout
    {
        public int ScheduledWorkoutId { get; set; } // Primary key
        public DateTime ScheduledDate { get; set; }
        public int WorkoutCategoryId { get; set; } // Foreign key to WorkoutCategory
        public WorkoutCategory WorkoutCategory { get; set; } = null!; // Navigation property to the related WorkoutCategory
        public bool IsCompleted { get; set; } // Indicates if the workout has been completed

    }
}
