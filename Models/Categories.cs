using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace MyInsuranceApi.Models
{
    [Table("mybic_category")]
    public class Category
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [MaxLength(255)]
        [Column("title")]
        public string? Title { get; set; }

        [MaxLength(255)]
        [Column("slug")]
        public string? Slug { get; set; }

        [Column("p_id")]
        public int? ParentId { get; set; } = 0;

        [Column("sort_order")]
        public int? SortOrder { get; set; }

        [Column("created_at")]
        public DateTime? CreatedAt { get; set; }

        [MaxLength(50)]
        [Column("created_by")]
        public string? CreatedBy { get; set; } = "0";

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }

        [MaxLength(50)]
        [Column("updated_by")]
        public string? UpdatedBy { get; set; } = "0";

        [Column("status")]
        public byte? Status { get; set; } = 1;

        [MaxLength(255)]
        [Column("link")]
        public string? Link { get; set; }

        [MaxLength(20)]
        [Column("code")]
        public string? Code { get; set; }

        [MaxLength(255)]
        [Column("short_title")]
        public string? ShortTitle { get; set; }

        [MaxLength(255)]
        [Column("icon")]
        public string? Icon { get; set; }

        [MaxLength(255)]
        [Column("picture")]
        public string? Picture { get; set; }

        [MaxLength(255)]
        [Column("picture_hover")]
        public string? PictureHover { get; set; }

        [MaxLength(255)]
        [Column("app_icon")]
        public string? AppIcon { get; set; }

        [MaxLength(255)]
        [Column("keyword")]
        public string? Keyword { get; set; }

        [Column("description", TypeName = "text")]
        public string? Description { get; set; }

        [Column("forweb")]
        public byte? ForWeb { get; set; }

        [Column("forapp")]
        public byte? ForApp { get; set; }

        [Column("for_agent")]
        public byte? ForAgent { get; set; }

        [Required]
        [Column("type")]
        public byte Type { get; set; }

        [Column("is_deleted")]
        public bool? IsDeleted { get; set; } = false;
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}