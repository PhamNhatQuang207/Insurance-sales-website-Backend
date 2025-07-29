using CsvHelper.Configuration.Attributes;

namespace MyInsuranceApi.Models.Csv
{
    public class ProductCsv
    {
        [Index(0)]
        public int Id { get; set; }

        [Index(1)]
        public string? Title { get; set; }

        [Index(2)]
        public string? Slug { get; set; }

        [Index(3)]
        public string? Description { get; set; }

        [Index(4)]
        public string? Content { get; set; }

        [Index(5)]
        public string? Picture { get; set; }

        [Index(6)]
        public string? SortOrder { get; set; }

        [Index(7)]
        public string? CreatedAt { get; set; }

        [Index(8)]
        public string? CreatedBy { get; set; }

        [Index(9)]
        public string? UpdatedAt { get; set; }

        [Index(10)]
        public string? UpdatedBy { get; set; }

        [Index(11)]
        public string? Status { get; set; }

        [Index(12)]
        public string? PId { get; set; }

        [Index(13)]
        public string? Keywords { get; set; }

        [Index(14)]
        public string? Focus { get; set; }

        [Index(15)]
        public string? OldPrice { get; set; }

        [Index(16)]
        public string? Price { get; set; }

        [Index(17)]
        public string? Code { get; set; }

        [Index(18)]
        public string? Related { get; set; }

        [Index(19)]
        public string? GId { get; set; }

        [Index(20)]
        public string? Type { get; set; }

        [Index(21)]
        public string? ShortTitle { get; set; }

        [Index(22)]
        public string? QuyenLoi { get; set; }

        [Index(23)]
        public string? BieuPhi { get; set; }

        [Index(24)]
        public string? BoiThuong { get; set; }

        [Index(25)]
        public string? Preorder { get; set; }

        [Index(26)]
        public string? PayLater { get; set; }

        [Index(27)]
        public string? RenewedStatus { get; set; }

        [Index(28)]
        public string? QuytacBieumau { get; set; }

        // Add more fields as needed based on your CSV structure
    }
}
