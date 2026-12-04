using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WebServerFitnessProject.Migrations
{
    /// <inheritdoc />
    public partial class CompleteWorkoutRoutines : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "ExerciseRoutines",
                columns: new[] { "ExerciseRoutineId", "ExerciseId", "Reps", "Sets", "WorkoutCategoryId" },
                values: new object[,]
                {
                    { 4, 4, 12, 3, 2 },
                    { 5, 5, 8, 3, 2 },
                    { 6, 6, 10, 3, 2 },
                    { 7, 7, 10, 4, 3 },
                    { 8, 8, 12, 3, 3 },
                    { 9, 9, 12, 3, 3 },
                    { 10, 10, 12, 3, 4 },
                    { 11, 11, 12, 3, 4 },
                    { 12, 12, 10, 3, 4 },
                    { 13, 13, 10, 3, 5 },
                    { 14, 14, 12, 3, 5 },
                    { 15, 15, 12, 3, 5 },
                    { 16, 16, 1, 3, 6 },
                    { 17, 17, 15, 3, 6 },
                    { 18, 18, 20, 3, 6 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ExerciseRoutines",
                keyColumn: "ExerciseRoutineId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "ExerciseRoutines",
                keyColumn: "ExerciseRoutineId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "ExerciseRoutines",
                keyColumn: "ExerciseRoutineId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "ExerciseRoutines",
                keyColumn: "ExerciseRoutineId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "ExerciseRoutines",
                keyColumn: "ExerciseRoutineId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "ExerciseRoutines",
                keyColumn: "ExerciseRoutineId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "ExerciseRoutines",
                keyColumn: "ExerciseRoutineId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "ExerciseRoutines",
                keyColumn: "ExerciseRoutineId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "ExerciseRoutines",
                keyColumn: "ExerciseRoutineId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "ExerciseRoutines",
                keyColumn: "ExerciseRoutineId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "ExerciseRoutines",
                keyColumn: "ExerciseRoutineId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "ExerciseRoutines",
                keyColumn: "ExerciseRoutineId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "ExerciseRoutines",
                keyColumn: "ExerciseRoutineId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "ExerciseRoutines",
                keyColumn: "ExerciseRoutineId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "ExerciseRoutines",
                keyColumn: "ExerciseRoutineId",
                keyValue: 18);
        }
    }
}
