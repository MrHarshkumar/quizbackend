using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Quiz.Migrations
{
    /// <inheritdoc />
    public partial class makequestiontable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Marks_Quize_QuizId",
                table: "Marks");

            migrationBuilder.DropForeignKey(
                name: "FK_Question_Quize_QuizeId",
                table: "Question");

            migrationBuilder.DropForeignKey(
                name: "FK_Quize_Teachers_TeacherId",
                table: "Quize");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Quize",
                table: "Quize");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Question",
                table: "Question");

            migrationBuilder.RenameTable(
                name: "Quize",
                newName: "Quizzes");

            migrationBuilder.RenameTable(
                name: "Question",
                newName: "Questions");

            migrationBuilder.RenameIndex(
                name: "IX_Quize_TeacherId",
                table: "Quizzes",
                newName: "IX_Quizzes_TeacherId");

            migrationBuilder.RenameIndex(
                name: "IX_Question_QuizeId",
                table: "Questions",
                newName: "IX_Questions_QuizeId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Quizzes",
                table: "Quizzes",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Questions",
                table: "Questions",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Marks_Quizzes_QuizId",
                table: "Marks",
                column: "QuizId",
                principalTable: "Quizzes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Questions_Quizzes_QuizeId",
                table: "Questions",
                column: "QuizeId",
                principalTable: "Quizzes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Quizzes_Teachers_TeacherId",
                table: "Quizzes",
                column: "TeacherId",
                principalTable: "Teachers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Marks_Quizzes_QuizId",
                table: "Marks");

            migrationBuilder.DropForeignKey(
                name: "FK_Questions_Quizzes_QuizeId",
                table: "Questions");

            migrationBuilder.DropForeignKey(
                name: "FK_Quizzes_Teachers_TeacherId",
                table: "Quizzes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Quizzes",
                table: "Quizzes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Questions",
                table: "Questions");

            migrationBuilder.RenameTable(
                name: "Quizzes",
                newName: "Quize");

            migrationBuilder.RenameTable(
                name: "Questions",
                newName: "Question");

            migrationBuilder.RenameIndex(
                name: "IX_Quizzes_TeacherId",
                table: "Quize",
                newName: "IX_Quize_TeacherId");

            migrationBuilder.RenameIndex(
                name: "IX_Questions_QuizeId",
                table: "Question",
                newName: "IX_Question_QuizeId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Quize",
                table: "Quize",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Question",
                table: "Question",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Marks_Quize_QuizId",
                table: "Marks",
                column: "QuizId",
                principalTable: "Quize",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Question_Quize_QuizeId",
                table: "Question",
                column: "QuizeId",
                principalTable: "Quize",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Quize_Teachers_TeacherId",
                table: "Quize",
                column: "TeacherId",
                principalTable: "Teachers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
