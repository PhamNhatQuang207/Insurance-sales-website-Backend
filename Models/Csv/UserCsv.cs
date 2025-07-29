using CsvHelper.Configuration.Attributes;

namespace MyInsuranceApi.Models.Csv
{
    public class UserCsv
    {
        [Index(0)]
        public int Id { get; set; }

        [Index(1)]
        public string? Username { get; set; }

        [Index(2)]
        public string? PasswordHash { get; set; }

        [Index(3)]
        public string? Role { get; set; }

        [Index(4)]
        public string? Email { get; set; }

        [Index(5)]
        public string? FullName { get; set; }

        [Index(6)]
        public string? CreatedAt { get; set; }

        [Index(7)]
        public string? RefreshToken { get; set; }

        [Index(8)]
        public string? RefreshTokenExpiryTime { get; set; }
    }
}
