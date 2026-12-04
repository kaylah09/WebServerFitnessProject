using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WebServerFitnessProject.Migrations
{
    /// <inheritdoc />
    public partial class SeedExerciseData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "MuscleGroups",
                columns: new[] { "MuscleGroupId", "Name" },
                values: new object[,]
                {
                    { 1, "Chest" },
                    { 2, "Back" },
                    { 3, "Legs" },
                    { 4, "Arms" },
                    { 5, "Shoulders" },
                    { 6, "Core" }
                });

            migrationBuilder.InsertData(
                table: "Exercises",
                columns: new[] { "ExerciseId", "Description", "DifficultyLevel", "Equipment", "MuscleGroupId", "Name" },
                values: new object[,]
                {
                    { 1, "Press a barbell upward while lying on a bench.", "Intermediate", "Barbell", 1, "Bench Press" },
                    { 2, "Lower and raise your body using your arms.", "Beginner", "Bodyweight", 1, "Push-Up" },
                    { 3, "Bring dumbbells together above your chest.", "Intermediate", "Dumbbells", 1, "Chest Fly" },
                    { 4, "Pull the cable bar toward your upper chest.", "Beginner", "Cable Machine", 2, "Lat Pulldown" },
                    { 5, "Pull your body upward toward an overhead bar.", "Advanced", "Pull-Up Bar", 2, "Pull-Up" },
                    { 6, "Pull a barbell toward your torso while bent forward.", "Intermediate", "Barbell", 2, "Bent-Over Row" },
                    { 7, "Lower your hips by bending your knees and return to standing.", "Intermediate", "Barbell", 3, "Squat" },
                    { 8, "Push a weighted platform away using your legs.", "Beginner", "Leg Press Machine", 3, "Leg Press" },
                    { 9, "Step forward and lower your body by bending both knees.", "Beginner", "Bodyweight", 3, "Lunge" },
                    { 10, "Curl dumbbells upward by bending your elbows.", "Beginner", "Dumbbells", 4, "Bicep Curl" },
                    { 11, "Push a cable attachment downward by extending your elbows.", "Beginner", "Cable Machine", 4, "Tricep Pushdown" },
                    { 12, "Curl dumbbells upward with your palms facing inward.", "Beginner", "Dumbbells", 4, "Hammer Curl" },
                    { 13, "Press dumbbells upward above your head.", "Intermediate", "Dumbbells", 5, "Shoulder Press" },
                    { 14, "Raise dumbbells outward to shoulder height.", "Beginner", "Dumbbells", 5, "Lateral Raise" },
                    { 15, "Raise dumbbells forward to shoulder height.", "Beginner", "Dumbbells", 5, "Front Raise" },
                    { 16, "Hold your body in a straight position using your forearms and toes.", "Beginner", "Bodyweight", 6, "Plank" },
                    { 17, "Lift your shoulders off the floor using your abdominal muscles.", "Beginner", "Bodyweight", 6, "Crunch" },
                    { 18, "Rotate your torso from side to side while seated.", "Intermediate", "Bodyweight", 6, "Russian Twist" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "ExerciseId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "ExerciseId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "ExerciseId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "ExerciseId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "ExerciseId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "ExerciseId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "ExerciseId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "ExerciseId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "ExerciseId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "ExerciseId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "ExerciseId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "ExerciseId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "ExerciseId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "ExerciseId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "ExerciseId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "ExerciseId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "ExerciseId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Exercises",
                keyColumn: "ExerciseId",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "MuscleGroups",
                keyColumn: "MuscleGroupId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "MuscleGroups",
                keyColumn: "MuscleGroupId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "MuscleGroups",
                keyColumn: "MuscleGroupId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "MuscleGroups",
                keyColumn: "MuscleGroupId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "MuscleGroups",
                keyColumn: "MuscleGroupId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "MuscleGroups",
                keyColumn: "MuscleGroupId",
                keyValue: 6);
        }
    }
}
