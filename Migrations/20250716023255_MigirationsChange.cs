using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BIC_be.Migrations
{
    /// <inheritdoc />
    public partial class MigirationsChange : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_mybic_user_username",
                schema: "dbo",
                table: "mybic_user");

            migrationBuilder.AlterColumn<string>(
                name: "username",
                schema: "dbo",
                table: "mybic_user",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "passwordHash",
                schema: "dbo",
                table: "mybic_user",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Role",
                schema: "dbo",
                table: "mybic_user",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_mybic_user_username",
                schema: "dbo",
                table: "mybic_user",
                column: "username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_mybic_user_username",
                schema: "dbo",
                table: "mybic_user");

            migrationBuilder.AlterColumn<string>(
                name: "username",
                schema: "dbo",
                table: "mybic_user",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "passwordHash",
                schema: "dbo",
                table: "mybic_user",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Role",
                schema: "dbo",
                table: "mybic_user",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_mybic_user_username",
                schema: "dbo",
                table: "mybic_user",
                column: "username",
                unique: true,
                filter: "[username] IS NOT NULL");
        }
    }
}
