using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BIC_be.Migrations
{
    /// <inheritdoc />
    public partial class CategoryMigrations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "mybic_category",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    title = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    slug = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    p_id = table.Column<int>(type: "int", nullable: true),
                    sort_order = table.Column<int>(type: "int", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    created_by = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    updated_by = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    status = table.Column<byte>(type: "tinyint", nullable: true),
                    link = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    short_title = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    icon = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    picture = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    picture_hover = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    app_icon = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    keyword = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    description = table.Column<string>(type: "text", nullable: true),
                    forweb = table.Column<byte>(type: "tinyint", nullable: true),
                    forapp = table.Column<byte>(type: "tinyint", nullable: true),
                    for_agent = table.Column<byte>(type: "tinyint", nullable: true),
                    type = table.Column<byte>(type: "tinyint", nullable: false),
                    is_deleted = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_mybic_category", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_mybic_products_g_id",
                schema: "dbo",
                table: "mybic_products",
                column: "g_id");

            migrationBuilder.AddForeignKey(
                name: "FK_mybic_products_mybic_category",
                schema: "dbo",
                table: "mybic_products",
                column: "g_id",
                principalTable: "mybic_category",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_mybic_products_mybic_category",
                schema: "dbo",
                table: "mybic_products");

            migrationBuilder.DropTable(
                name: "mybic_category");

            migrationBuilder.DropIndex(
                name: "IX_mybic_products_g_id",
                schema: "dbo",
                table: "mybic_products");
        }
    }
}
