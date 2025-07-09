using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BIC_be.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "dbo");

            migrationBuilder.CreateTable(
                name: "mybic_products",
                schema: "dbo",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    slug = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    content = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    picture = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    sort_order = table.Column<int>(type: "int", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    created_by = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    updated_by = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    status = table.Column<byte>(type: "tinyint", nullable: true),
                    p_id = table.Column<int>(type: "int", nullable: true),
                    keywords = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    focus = table.Column<byte>(type: "tinyint", nullable: true),
                    old_price = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    price = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    related = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    g_id = table.Column<int>(type: "int", nullable: true),
                    type = table.Column<int>(type: "int", nullable: true),
                    short_title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    quyen_loi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    bieu_phi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    boi_thuong = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    preorder = table.Column<byte>(type: "tinyint", nullable: true),
                    pay_later = table.Column<byte>(type: "tinyint", nullable: true),
                    renewed_status = table.Column<byte>(type: "tinyint", nullable: true),
                    quytac_bieumau = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    agency_only = table.Column<byte>(type: "tinyint", nullable: true),
                    content_app = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    dieukhoan_thanhtoan = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    status_app = table.Column<byte>(type: "tinyint", nullable: true),
                    is_deleted = table.Column<bool>(type: "bit", nullable: true),
                    quyen_loi_app = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    bieu_phi_app = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    boi_thuong_app = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    quytac_bieumau_app = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    dieukhoan_thanhtoan_app = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    doi_tuong = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    pham_vi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    thoi_gian_cho = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    doi_tuong_app = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    pham_vi_app = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    thoi_gian_cho_app = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    g_name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    picture_app = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    icon = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    icon_app = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    target = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_mybic_products", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    time_create = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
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
                    payment_status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValue: "Pending")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_mybic_products",
                        column: x => x.product_id,
                        principalSchema: "dbo",
                        principalTable: "mybic_products",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_mybic_products_slug",
                schema: "dbo",
                table: "mybic_products",
                column: "slug",
                unique: true,
                filter: "[slug] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_product_id",
                table: "Orders",
                column: "product_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "mybic_products",
                schema: "dbo");
        }
    }
}
