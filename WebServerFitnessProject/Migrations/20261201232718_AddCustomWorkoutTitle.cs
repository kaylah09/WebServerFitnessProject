using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebServerFitnessProject.Migrations
{
    /// <inheritdoc />
    public partial class AddCustomWorkoutTitle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ScheduledWorkouts_WorkoutCategories_WorkoutCategoryId",
                table: "ScheduledWorkouts");

            migrationBuilder.AlterColumn<int>(
                name: "WorkoutCategoryId",
                table: "ScheduledWorkouts",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "ScheduledWorkouts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddForeignKey(
                name: "FK_ScheduledWorkouts_WorkoutCategories_WorkoutCategoryId",
                table: "ScheduledWorkouts",
                column: "WorkoutCategoryId",
                principalTable: "WorkoutCategories",
                principalColumn: "WorkoutCategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ScheduledWorkouts_WorkoutCategories_WorkoutCategoryId",
                table: "ScheduledWorkouts");

            migrationBuilder.DropColumn(
                name: "Title",
                table: "ScheduledWorkouts");

            migrationBuilder.AlterColumn<int>(
                name: "WorkoutCategoryId",
                table: "ScheduledWorkouts",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ScheduledWorkouts_WorkoutCategories_WorkoutCategoryId",
                table: "ScheduledWorkouts",
                column: "WorkoutCategoryId",
                principalTable: "WorkoutCategories",
                principalColumn: "WorkoutCategoryId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
