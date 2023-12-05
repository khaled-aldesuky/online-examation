using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace online_exam.Migrations
{
    /// <inheritdoc />
    public partial class initial2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserExamAttempt_User_UserId",
                table: "UserExamAttempt");

            migrationBuilder.DropIndex(
                name: "IX_UserExamAttempt_UserId",
                table: "UserExamAttempt");

            migrationBuilder.DropPrimaryKey(
                name: "PK_User",
                table: "User");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "UserExamAttempt");

            migrationBuilder.AddColumn<string>(
                name: "UserEmail",
                table: "UserExamAttempt",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "User",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "UserId",
                table: "User",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_User",
                table: "User",
                column: "Email");

            migrationBuilder.CreateIndex(
                name: "IX_UserExamAttempt_UserEmail",
                table: "UserExamAttempt",
                column: "UserEmail");

            migrationBuilder.AddForeignKey(
                name: "FK_UserExamAttempt_User_UserEmail",
                table: "UserExamAttempt",
                column: "UserEmail",
                principalTable: "User",
                principalColumn: "Email");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserExamAttempt_User_UserEmail",
                table: "UserExamAttempt");

            migrationBuilder.DropIndex(
                name: "IX_UserExamAttempt_UserEmail",
                table: "UserExamAttempt");

            migrationBuilder.DropPrimaryKey(
                name: "PK_User",
                table: "User");

            migrationBuilder.DropColumn(
                name: "UserEmail",
                table: "UserExamAttempt");

            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "UserExamAttempt",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "UserId",
                table: "User",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "User",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_User",
                table: "User",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserExamAttempt_UserId",
                table: "UserExamAttempt",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserExamAttempt_User_UserId",
                table: "UserExamAttempt",
                column: "UserId",
                principalTable: "User",
                principalColumn: "UserId");
        }
    }
}
