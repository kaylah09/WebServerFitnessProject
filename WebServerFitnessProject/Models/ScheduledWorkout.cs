namespace WebServerFitnessProject.Models
{
    public class ScheduledWorkout
    {
        public int ScheduledWorkoutId { get; set; }

        public string Title { get; set; } = string.Empty;

        public DateTime ScheduledDate { get; set; }

        public int? WorkoutCategoryId { get; set; }

        public WorkoutCategory? WorkoutCategory { get; set; }

        public bool IsCompleted { get; set; }
    }
}