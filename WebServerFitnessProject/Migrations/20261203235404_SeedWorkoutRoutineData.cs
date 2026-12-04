using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WebServerFitnessProject.Migrations
{
    /// <inheritdoc />
    public partial class SeedWorkoutRoutineData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "WorkoutCategories",
                columns: new[] { "WorkoutCategoryId", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "Exercises targeting the chest muscles.", "Chest Day" },
                    { 2, "Exercises targeting the back muscles.", "Back Day" },
                    { 3, "Exercises targeting the lower body.", "Leg Day" },
                    { 4, "Exercises targeting the biceps and triceps.", "Arm Day" },
                    { 5, "Exercises targeting the shoulder muscles.", "Shoulder Day" },
                    { 6, "Exercises targeting the core muscles.", "Core Day" }
                });

            migrationBuilder.InsertData(
                table: "ExerciseRoutines",
                columns: new[] { "ExerciseRoutineId", "ExerciseId", "Reps", "Sets", "WorkoutCategoryId" },
                values: new object[,]
                {
                    { 1, 1, 10, 3, 1 },
                    { 2, 2, 15, 3, 1 },
                    { 3, 3, 12, 3, 1 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ExerciseRoutines",
                keyColumn: "ExerciseRoutineId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "ExerciseRoutines",
                keyColumn: "ExerciseRoutineId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "ExerciseRoutines",
                keyColumn: "ExerciseRoutineId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "WorkoutCategories",
                keyColumn: "WorkoutCategoryId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "WorkoutCategories",
                keyColumn: "WorkoutCategoryId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "WorkoutCategories",
                keyColumn: "WorkoutCategoryId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "WorkoutCategories",
                keyColumn: "WorkoutCategoryId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "WorkoutCategories",
                keyColumn: "WorkoutCategoryId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "WorkoutCategories",
                keyColumn: "WorkoutCategoryId",
                keyValue: 1);
        }
    }
}
