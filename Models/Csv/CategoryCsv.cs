using CsvHelper.Configuration.Attributes;

namespace MyInsuranceApi.Models.Csv
{
    public class CategoryCsv
    {
        [Index(0)]
        public int Id { get; set; }

        [Index(1)]
        public string? Title { get; set; }

        [Index(2)]
        public string? Slug { get; set; }

        [Index(3)]
        public string? ParentId { get; set; }

        [Index(4)]
        public string? SortOrder { get; set; }

        [Index(5)]
        public string? CreatedAt { get; set; }

        [Index(6)]
        public string? CreatedBy { get; set; }

        [Index(7)]
        public string? UpdatedAt { get; set; }

        [Index(8)]
        public string? UpdatedBy { get; set; }

        [Index(9)]
        public string? Status { get; set; }

        [Index(10)]
        public string? Link { get; set; }

        [Index(11)]
        public string? Code { get; set; }

        [Index(12)]
        public string? ShortTitle { get; set; }

        [Index(13)]
        public string? Icon { get; set; }

        [Index(14)]
        public string? Picture { get; set; }

        [Index(15)]
        public string? PictureHover { get; set; }

        [Index(16)]
        public string? AppIcon { get; set; }

        [Index(17)]
        public string? Keyword { get; set; }

        [Index(18)]
        public string? Description { get; set; }

        [Index(19)]
        public string? ForWeb { get; set; }

        [Index(20)]
        public string? ForApp { get; set; }

        [Index(21)]
        public string? ForAgent { get; set; }

        [Index(22)]
        public string? Type { get; set; }

        [Index(23)]
        public string? IsDeleted { get; set; }
    }
}
