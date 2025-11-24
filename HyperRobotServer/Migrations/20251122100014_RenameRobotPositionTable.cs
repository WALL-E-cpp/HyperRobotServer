using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HyperRobotServer.Migrations
{
    /// <inheritdoc />
    public partial class RenameRobotPositionTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_robot_position_problems_problem_id",
                table: "robot_position");

            migrationBuilder.DropPrimaryKey(
                name: "PK_robot_position",
                table: "robot_position");

            migrationBuilder.RenameTable(
                name: "robot_position",
                newName: "robot_positions");

            migrationBuilder.RenameIndex(
                name: "IX_robot_position_problem_id",
                table: "robot_positions",
                newName: "IX_robot_positions_problem_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_robot_positions",
                table: "robot_positions",
                column: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_robot_positions_problems_problem_id",
                table: "robot_positions",
                column: "problem_id",
                principalTable: "problems",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_robot_positions_problems_problem_id",
                table: "robot_positions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_robot_positions",
                table: "robot_positions");

            migrationBuilder.RenameTable(
                name: "robot_positions",
                newName: "robot_position");

            migrationBuilder.RenameIndex(
                name: "IX_robot_positions_problem_id",
                table: "robot_position",
                newName: "IX_robot_position_problem_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_robot_position",
                table: "robot_position",
                column: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_robot_position_problems_problem_id",
                table: "robot_position",
                column: "problem_id",
                principalTable: "problems",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
