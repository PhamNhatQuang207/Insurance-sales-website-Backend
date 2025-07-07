using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace BIC_be.Models;
[Table("mybic_products")]
public class Product
{
     [Key] 
    [Column("id")]
    public int Id { get; set; }

    [Column("title")]
    public string? ProductName { get; set; } 

    [Column("slug")]
    public string? Slug { get; set; }

    [Column("description")]
    public string? Description { get; set; }

    [Column("content")]
    public string? Content { get; set; }

    [Column("picture")]
    public string? ImageUrl { get; set; }

    [Column("sort_order")]
    public int? SortOrder { get; set; }

    [Column("created_at")]
    public DateTime? CreatedAt { get; set; }

    [Column("created_by")]
    public string? CreatedBy { get; set; }

    [Column("updated_at")]
    public DateTime? UpdatedAt { get; set; }

    [Column("updated_by")]
    public string? UpdatedBy { get; set; }

    [Column("status")]
    public byte? Status { get; set; }

    [Column("p_id")]
    public int? PId { get; set; }

    [Column("keywords")]
    public string? Keywords { get; set; }

    [Column("focus")]
    public byte? Focus { get; set; }

    [Column("old_price")]
    public decimal? OldPrice { get; set; }

    [Column("price")]
    public decimal? Price { get; set; }

    [Column("code")]
    public string? ProductCode { get; set; }

    [Column("related")]
    public string? Related { get; set; }

    [Column("g_id")]
    public int? GId { get; set; }

    [Column("type")]
    public int? Type { get; set; }

    [Column("short_title")]
    public string? ShortTitle { get; set; }

    [Column("quyen_loi")]
    public string? Benefits { get; set; }

    [Column("bieu_phi")]
    public string? PremiumTable { get; set; }

    [Column("boi_thuong")]
    public string? CompensationInfo { get; set; }

    [Column("preorder")]
    public byte? PreOrder { get; set; }

    [Column("pay_later")]
    public byte? PayLater { get; set; }

    [Column("renewed_status")]
    public byte? RenewedStatus { get; set; }

    [Column("quytac_bieumau")]
    public string? RulesAndForms { get; set; }

    [Column("agency_only")]
    public byte? AgencyOnly { get; set; }

    [Column("content_app")]
    public string? ContentApp { get; set; }

    [Column("dieukhoan_thanhtoan")]
    public string? PaymentTerms { get; set; }

    [Column("status_app")]
    public byte? StatusApp { get; set; }

    [Column("is_deleted")]
    public bool? IsDeleted { get; set; }

    [Column("quyen_loi_app")]
    public string? BenefitsApp { get; set; }

    [Column("bieu_phi_app")]
    public string? PremiumTableApp { get; set; }

    [Column("boi_thuong_app")]
    public string? CompensationInfoApp { get; set; }

    [Column("quytac_bieumau_app")]
    public string? RulesAndFormsApp { get; set; }

    [Column("dieukhoan_thanhtoan_app")]
    public string? PaymentTermsApp { get; set; }

    [Column("doi_tuong")]
    public string? TargetAudience { get; set; }

    [Column("pham_vi")]
    public string? CoverageScope { get; set; }

    [Column("thoi_gian_cho")]
    public string? WaitingPeriod { get; set; }

    [Column("doi_tuong_app")]
    public string? TargetAudienceApp { get; set; }

    [Column("pham_vi_app")]
    public string? CoverageScopeApp { get; set; }

    [Column("thoi_gian_cho_app")]
    public string? WaitingPeriodApp { get; set; }

    [Column("g_name")]
    public string? GName { get; set; }

    [Column("picture_app")]
    public string? PictureApp { get; set; }

    [Column("icon")]
    public string? Icon { get; set; }

    [Column("icon_app")]
    public string? IconApp { get; set; }

    [Column("target")]
    public int? Target { get; set; }
}
