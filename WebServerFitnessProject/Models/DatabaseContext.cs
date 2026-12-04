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
            modelBuilder.Entity<WorkoutCategory>().HasData(
    new WorkoutCategory
    {
        WorkoutCategoryId = 1,
        Name = "Chest Day",
        Description = "Exercises targeting the chest muscles."
    },
    new WorkoutCategory
    {
        WorkoutCategoryId = 2,
        Name = "Back Day",
        Description = "Exercises targeting the back muscles."
    },
    new WorkoutCategory
    {
        WorkoutCategoryId = 3,
        Name = "Leg Day",
        Description = "Exercises targeting the lower body."
    },
    new WorkoutCategory
    {
        WorkoutCategoryId = 4,
        Name = "Arm Day",
        Description = "Exercises targeting the biceps and triceps."
    },
    new WorkoutCategory
    {
        WorkoutCategoryId = 5,
        Name = "Shoulder Day",
        Description = "Exercises targeting the shoulder muscles."
    },
    new WorkoutCategory
    {
        WorkoutCategoryId = 6,
        Name = "Core Day",
        Description = "Exercises targeting the core muscles."
    }
);
            modelBuilder.Entity<ExerciseRoutine>().HasData(

    // Chest Day
    new ExerciseRoutine
    {
        ExerciseRoutineId = 1,
        WorkoutCategoryId = 1,
        ExerciseId = 1,
        Sets = 3,
        Reps = 10
    },
    new ExerciseRoutine
    {
        ExerciseRoutineId = 2,
        WorkoutCategoryId = 1,
        ExerciseId = 2,
        Sets = 3,
        Reps = 15
    },
    new ExerciseRoutine
    {
        ExerciseRoutineId = 3,
        WorkoutCategoryId = 1,
        ExerciseId = 3,
        Sets = 3,
        Reps = 12
    },

    // Back Day
    new ExerciseRoutine
    {
        ExerciseRoutineId = 4,
        WorkoutCategoryId = 2,
        ExerciseId = 4,
        Sets = 3,
        Reps = 12
    },
    new ExerciseRoutine
    {
        ExerciseRoutineId = 5,
        WorkoutCategoryId = 2,
        ExerciseId = 5,
        Sets = 3,
        Reps = 8
    },
    new ExerciseRoutine
    {
        ExerciseRoutineId = 6,
        WorkoutCategoryId = 2,
        ExerciseId = 6,
        Sets = 3,
        Reps = 10
    },

    // Leg Day
    new ExerciseRoutine
    {
        ExerciseRoutineId = 7,
        WorkoutCategoryId = 3,
        ExerciseId = 7,
        Sets = 4,
        Reps = 10
    },
    new ExerciseRoutine
    {
        ExerciseRoutineId = 8,
        WorkoutCategoryId = 3,
        ExerciseId = 8,
        Sets = 3,
        Reps = 12
    },
    new ExerciseRoutine
    {
        ExerciseRoutineId = 9,
        WorkoutCategoryId = 3,
        ExerciseId = 9,
        Sets = 3,
        Reps = 12
    },

    // Arm Day
    new ExerciseRoutine
    {
        ExerciseRoutineId = 10,
        WorkoutCategoryId = 4,
        ExerciseId = 10,
        Sets = 3,
        Reps = 12
    },
    new ExerciseRoutine
    {
        ExerciseRoutineId = 11,
        WorkoutCategoryId = 4,
        ExerciseId = 11,
        Sets = 3,
        Reps = 12
    },
    new ExerciseRoutine
    {
        ExerciseRoutineId = 12,
        WorkoutCategoryId = 4,
        ExerciseId = 12,
        Sets = 3,
        Reps = 10
    },

    // Shoulder Day
    new ExerciseRoutine
    {
        ExerciseRoutineId = 13,
        WorkoutCategoryId = 5,
        ExerciseId = 13,
        Sets = 3,
        Reps = 10
    },
    new ExerciseRoutine
    {
        ExerciseRoutineId = 14,
        WorkoutCategoryId = 5,
        ExerciseId = 14,
        Sets = 3,
        Reps = 12
    },
    new ExerciseRoutine
    {
        ExerciseRoutineId = 15,
        WorkoutCategoryId = 5,
        ExerciseId = 15,
        Sets = 3,
        Reps = 12
    },

    // Core Day
    new ExerciseRoutine
    {
        ExerciseRoutineId = 16,
        WorkoutCategoryId = 6,
        ExerciseId = 16,
        Sets = 3,
        Reps = 1
    },
    new ExerciseRoutine
    {
        ExerciseRoutineId = 17,
        WorkoutCategoryId = 6,
        ExerciseId = 17,
        Sets = 3,
        Reps = 15
    },
    new ExerciseRoutine
    {
        ExerciseRoutineId = 18,
        WorkoutCategoryId = 6,
        ExerciseId = 18,
        Sets = 3,
        Reps = 20
    }
);
        }
    }
}
