using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BIC_be.Migrations
{
    /// <inheritdoc />
    public partial class UpdateModelChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_mybic_products_mybic_category_CategoryId",
                schema: "dbo",
                table: "mybic_products");

            migrationBuilder.DropIndex(
                name: "IX_mybic_products_CategoryId",
                schema: "dbo",
                table: "mybic_products");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                schema: "dbo",
                table: "mybic_products");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CategoryId",
                schema: "dbo",
                table: "mybic_products",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_mybic_products_CategoryId",
                schema: "dbo",
                table: "mybic_products",
                column: "CategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_mybic_products_mybic_category_CategoryId",
                schema: "dbo",
                table: "mybic_products",
                column: "CategoryId",
                principalTable: "mybic_category",
                principalColumn: "id");
        }
    }
}
