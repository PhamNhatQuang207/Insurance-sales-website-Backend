using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BIC_be.Migrations
{
    /// <inheritdoc />
    public partial class CartMigrations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "created_at",
                schema: "dbo",
                table: "mybic_user",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "mybic_cart",
                schema: "dbo",
                columns: table => new
                {
                    CartId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifiedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_mybic_cart", x => x.CartId);
                });

            migrationBuilder.CreateTable(
                name: "CartItems",
                schema: "dbo",
                columns: table => new
                {
                    CartItemId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CartId = table.Column<int>(type: "int", nullable: false),
                    time_create = table.Column<DateTime>(type: "datetime2", nullable: false),
                    product_id = table.Column<int>(type: "int", nullable: false),
                    product_name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    buyer_name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    buyer_id = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    buyer_email = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    buyer_phone = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    buyer_address = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    buyer_note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    receiver_name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    receiver_address = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    receiver_note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    payment_status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CartItems", x => x.CartItemId);
                    table.ForeignKey(
                        name: "FK_CartItems_Cart",
                        column: x => x.CartId,
                        principalSchema: "dbo",
                        principalTable: "mybic_cart",
                        principalColumn: "CartId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CartItems_Products",
                        column: x => x.product_id,
                        principalSchema: "dbo",
                        principalTable: "mybic_products",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CartItems_CartId",
                schema: "dbo",
                table: "CartItems",
                column: "CartId");

            migrationBuilder.CreateIndex(
                name: "IX_CartItems_product_id",
                schema: "dbo",
                table: "CartItems",
                column: "product_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CartItems",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "mybic_cart",
                schema: "dbo");

            migrationBuilder.AlterColumn<DateTime>(
                name: "created_at",
                schema: "dbo",
                table: "mybic_user",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");
        }
    }
}
