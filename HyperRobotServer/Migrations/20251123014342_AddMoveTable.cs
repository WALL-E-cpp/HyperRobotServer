using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HyperRobotServer.Migrations
{
    /// <inheritdoc />
    public partial class AddMoveTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.RenameColumn(
                name: "robot_id",
                table: "robot_positions",
                newName: "robot_index");

            migrationBuilder.RenameColumn(
                name: "previous_id",
                table: "robot_positions",
                newName: "move_id");

            migrationBuilder.RenameColumn(
                name: "robot_id",
                table: "goals",
                newName: "robot_index");

            migrationBuilder.CreateTable(
                name: "moves",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    problem_id = table.Column<int>(type: "int", nullable: false),
                    previous_move = table.Column<int>(type: "int", nullable: true),
                    robot_index = table.Column<int>(type: "int", nullable: false),
                    direction = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_moves", x => x.id);
                    table.ForeignKey(
                        name: "FK_moves_problems_problem_id",
                        column: x => x.problem_id,
                        principalTable: "problems",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_robot_positions_move_id",
                table: "robot_positions",
                column: "move_id");

            migrationBuilder.CreateIndex(
                name: "IX_robot_positions_problem_id_move_id_robot_index",
                table: "robot_positions",
                columns: new[] { "problem_id", "move_id", "robot_index" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_moves_problem_id",
                table: "moves",
                column: "problem_id");

            migrationBuilder.AddForeignKey(
                name: "FK_robot_positions_moves_move_id",
                table: "robot_positions",
                column: "move_id",
                principalTable: "moves",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_robot_positions_moves_move_id",
                table: "robot_positions");

            migrationBuilder.DropTable(
                name: "moves");

            migrationBuilder.DropIndex(
                name: "IX_robot_positions_move_id",
                table: "robot_positions");

            migrationBuilder.DropIndex(
                name: "IX_robot_positions_problem_id_move_id_robot_index",
                table: "robot_positions");

            migrationBuilder.RenameColumn(
                name: "robot_index",
                table: "robot_positions",
                newName: "robot_id");

            migrationBuilder.RenameColumn(
                name: "move_id",
                table: "robot_positions",
                newName: "previous_id");

            migrationBuilder.RenameColumn(
                name: "robot_index",
                table: "goals",
                newName: "robot_id");

            migrationBuilder.CreateIndex(
                name: "IX_robot_positions_problem_id",
                table: "robot_positions",
                column: "problem_id");
        }
    }
}
