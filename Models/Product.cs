// Models/Product.cs
using System; // Cần thiết cho DateTime
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MyInsuranceApi.Models
{
    [Table("mybic_products", Schema = "dbo")]
    public class Product
    {
        [Key]
        [Column("id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Column("title")]
        public string? Title { get; set; } // nvarchar(255) -> string?

        [Column("slug")]
        public string? Slug { get; set; } // varchar(255) -> string? 

        [Column("description")]
        public string? Description { get; set; } // nvarchar(max) -> string?

        [Column("content")]
        public string? Content { get; set; } // nvarchar(max) -> string?

        [Column("picture")]
        public string? Picture { get; set; } // nvarchar(max) -> string?

        [Column("sort_order")]
        public int? Sort_Order { get; set; } // int -> int?

        [Column("created_at")]
        public DateTime? Created_At { get; set; } // datetime -> DateTime?

        [Column("created_by")]
        public string? Created_By { get; set; } // nvarchar(50) -> string?

        [Column("updated_at")]
        public DateTime? Updated_At { get; set; } // datetime -> DateTime?

        [Column("updated_by")]
        public string? Updated_By { get; set; } // nvarchar(50) -> string?

        [Column("status")]
        public byte? Status { get; set; } // tinyint -> byte?

        [Column("p_id")]
        public int? P_Id { get; set; } // int -> int?

        [Column("keywords")]
        public string? Keywords { get; set; } // varchar(255) -> string?

        [Column("focus")]
        public byte? Focus { get; set; } // tinyint -> byte?

        [Column("old_price")]
        public decimal? Old_Price { get; set; } // decimal(18,0) -> decimal?

        [Column("price")]
        public decimal? Price { get; set; } // decimal(18,0) -> decimal?

        [Column("code")]
        public string? Code { get; set; } // varchar(255) -> string?

        [Column("related")]
        public string? Related { get; set; } // nvarchar(max) -> string?

        [Column("g_id")]
        public int? G_Id { get; set; } // int -> int?

        [Column("type")]
        public int? Type { get; set; } // int -> int?

        [Column("short_title")]
        public string? Short_Title { get; set; } // nvarchar(255) -> string?

        [Column("quyen_loi")]
        public string? Quyen_Loi { get; set; } // nvarchar(max) -> string?

        [Column("bieu_phi")]
        public string? Bieu_Phi { get; set; } // nvarchar(max) -> string?

        [Column("boi_thuong")]
        public string? Boi_Thuong { get; set; } // nvarchar(max) -> string?

        [Column("preorder")]
        public byte? Preorder { get; set; } // tinyint -> byte?

        [Column("pay_later")]
        public byte? Pay_Later { get; set; } // tinyint -> byte?

        [Column("renewed_status")]
        public byte? Renewed_Status { get; set; } // tinyint -> byte?

        [Column("quytac_bieumau")]
        public string? Quytac_Bieumau { get; set; } // nvarchar(max) -> string?

        [Column("agency_only")]
        public byte? Agency_Only { get; set; } // tinyint -> byte?

        [Column("content_app")]
        public string? Content_App { get; set; } // nvarchar(max) -> string?

        [Column("dieukhoan_thanhtoan")]
        public string? Dieukhoan_Thanhtoan { get; set; } // nvarchar(max) -> string?

        [Column("status_app")]
        public byte? Status_App { get; set; } // tinyint -> byte?

        [Column("is_deleted")]
        public bool? Is_Deleted { get; set; } // bit -> bool?

        [Column("quyen_loi_app")]
        public string? Quyen_Loi_App { get; set; } // nvarchar(max) -> string?

        [Column("bieu_phi_app")]
        public string? Bieu_Phi_App { get; set; } // nvarchar(max) -> string?

        [Column("boi_thuong_app")]
        public string? Boi_Thuong_App { get; set; } // nvarchar(max) -> string?

        [Column("quytac_bieumau_app")]
        public string? Quytac_Bieumau_App { get; set; } // nvarchar(max) -> string?

        [Column("dieukhoan_thanhtoan_app")]
        public string? Dieukhoan_Thanhtoan_App { get; set; } // nvarchar(max) -> string?

        [Column("doi_tuong")]
        public string? Doi_Tuong { get; set; } // nvarchar(max) -> string?

        [Column("pham_vi")]
        public string? Pham_Vi { get; set; } // nvarchar(max) -> string?

        [Column("thoi_gian_cho")]
        public string? Thoi_Gian_Cho { get; set; } // nvarchar(max) -> string?

        [Column("doi_tuong_app")]
        public string? Doi_Tuong_App { get; set; } // nvarchar(max) -> string?

        [Column("pham_vi_app")]
        public string? Pham_Vi_App { get; set; } // nvarchar(max) -> string?

        [Column("thoi_gian_cho_app")]
        public string? Thoi_Gian_Cho_App { get; set; } // nvarchar(max) -> string?

        [Column("g_name")]
        public string? G_Name { get; set; } // nvarchar(100) -> string?

        [Column("picture_app")]
        public string? Picture_App { get; set; } // nvarchar(max) -> string?

        [Column("icon")]
        public string? Icon { get; set; } // nvarchar(max) -> string?

        [Column("icon_app")]
        public string? Icon_App { get; set; } // nvarchar(max) -> string?

        [Column("target")]
        public int? Target { get; set; } // int -> int?
        [ForeignKey("G_Id")]
        public Category? Category { get; set; }
    }
}