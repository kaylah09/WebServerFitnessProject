using Microsoft.EntityFrameworkCore;

namespace WebServerFitnessProject.Models
{
    public class DatabaseContext : DbContext
    {
        public DatabaseContext(DbContextOptions<DatabaseContext> options)
            : base(options)
        {
        }

        public DbSet<Exercise> Exercises { get; set; }
        public DbSet<MuscleGroup> MuscleGroups { get; set; }
        public DbSet<WorkoutCategory> WorkoutCategories { get; set; }
        public DbSet<ExerciseRoutine> ExerciseRoutines { get; set; }
        public DbSet<ScheduledWorkout> ScheduledWorkouts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<MuscleGroup>().HasData(
                new MuscleGroup { MuscleGroupId = 1, Name = "Chest" },
                new MuscleGroup { MuscleGroupId = 2, Name = "Back" },
                new MuscleGroup { MuscleGroupId = 3, Name = "Legs" },
                new MuscleGroup { MuscleGroupId = 4, Name = "Arms" },
                new MuscleGroup { MuscleGroupId = 5, Name = "Shoulders" },
                new MuscleGroup { MuscleGroupId = 6, Name = "Core" }
            );

            modelBuilder.Entity<Exercise>().HasData(
                // Chest
                new Exercise
                {
                    ExerciseId = 1,
                    Name = "Bench Press",
                    Description = "Press a barbell upward while lying on a bench.",
                    DifficultyLevel = "Intermediate",
                    Equipment = "Barbell",
                    MuscleGroupId = 1
                },
                new Exercise
                {
                    ExerciseId = 2,
                    Name = "Push-Up",
                    Description = "Lower and raise your body using your arms.",
                    DifficultyLevel = "Beginner",
                    Equipment = "Bodyweight",
                    MuscleGroupId = 1
                },
                new Exercise
                {
                    ExerciseId = 3,
                    Name = "Chest Fly",
                    Description = "Bring dumbbells together above your chest.",
                    DifficultyLevel = "Intermediate",
                    Equipment = "Dumbbells",
                    MuscleGroupId = 1
                },

                // Back
                new Exercise
                {
                    ExerciseId = 4,
                    Name = "Lat Pulldown",
                    Description = "Pull the cable bar toward your upper chest.",
                    DifficultyLevel = "Beginner",
                    Equipment = "Cable Machine",
                    MuscleGroupId = 2
                },
                new Exercise
                {
                    ExerciseId = 5,
                    Name = "Pull-Up",
                    Description = "Pull your body upward toward an overhead bar.",
                    DifficultyLevel = "Advanced",
                    Equipment = "Pull-Up Bar",
                    MuscleGroupId = 2
                },
                new Exercise
                {
                    ExerciseId = 6,
                    Name = "Bent-Over Row",
                    Description = "Pull a barbell toward your torso while bent forward.",
                    DifficultyLevel = "Intermediate",
                    Equipment = "Barbell",
                    MuscleGroupId = 2
                },

                // Legs
                new Exercise
                {
                    ExerciseId = 7,
                    Name = "Squat",
                    Description = "Lower your hips by bending your knees and return to standing.",
                    DifficultyLevel = "Intermediate",
                    Equipment = "Barbell",
                    MuscleGroupId = 3
                },
                new Exercise
                {
                    ExerciseId = 8,
                    Name = "Leg Press",
                    Description = "Push a weighted platform away using your legs.",
                    DifficultyLevel = "Beginner",
                    Equipment = "Leg Press Machine",
                    MuscleGroupId = 3
                },
                new Exercise
                {
                    ExerciseId = 9,
                    Name = "Lunge",
                    Description = "Step forward and lower your body by bending both knees.",
                    DifficultyLevel = "Beginner",
                    Equipment = "Bodyweight",
                    MuscleGroupId = 3
                },

                // Arms
                new Exercise
                {
                    ExerciseId = 10,
                    Name = "Bicep Curl",
                    Description = "Curl dumbbells upward by bending your elbows.",
                    DifficultyLevel = "Beginner",
                    Equipment = "Dumbbells",
                    MuscleGroupId = 4
                },
                new Exercise
                {
                    ExerciseId = 11,
                    Name = "Tricep Pushdown",
                    Description = "Push a cable attachment downward by extending your elbows.",
                    DifficultyLevel = "Beginner",
                    Equipment = "Cable Machine",
                    MuscleGroupId = 4
                },
                new Exercise
                {
                    ExerciseId = 12,
                    Name = "Hammer Curl",
                    Description = "Curl dumbbells upward with your palms facing inward.",
                    DifficultyLevel = "Beginner",
                    Equipment = "Dumbbells",
                    MuscleGroupId = 4
                },

                // Shoulders
                new Exercise
                {
                    ExerciseId = 13,
                    Name = "Shoulder Press",
                    Description = "Press dumbbells upward above your head.",
                    DifficultyLevel = "Intermediate",
                    Equipment = "Dumbbells",
                    MuscleGroupId = 5
                },
                new Exercise
                {
                    ExerciseId = 14,
                    Name = "Lateral Raise",
                    Description = "Raise dumbbells outward to shoulder height.",
                    DifficultyLevel = "Beginner",
                    Equipment = "Dumbbells",
                    MuscleGroupId = 5
                },
                new Exercise
                {
                    ExerciseId = 15,
                    Name = "Front Raise",
                    Description = "Raise dumbbells forward to shoulder height.",
                    DifficultyLevel = "Beginner",
                    Equipment = "Dumbbells",
                    MuscleGroupId = 5
                },

                // Core
                new Exercise
                {
                    ExerciseId = 16,
                    Name = "Plank",
                    Description = "Hold your body in a straight position using your forearms and toes.",
                    DifficultyLevel = "Beginner",
                    Equipment = "Bodyweight",
                    MuscleGroupId = 6
                },
                new Exercise
                {
                    ExerciseId = 17,
                    Name = "Crunch",
                    Description = "Lift your shoulders off the floor using your abdominal muscles.",
                    DifficultyLevel = "Beginner",
                    Equipment = "Bodyweight",
                    MuscleGroupId = 6
                },
                new Exercise
                {
                    ExerciseId = 18,
                    Name = "Russian Twist",
                    Description = "Rotate your torso from side to side while seated.",
                    DifficultyLevel = "Intermediate",
                    Equipment = "Bodyweight",
                    MuscleGroupId = 6
                }
            );
        }
    }
}
