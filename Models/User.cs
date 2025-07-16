using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace MyInsuranceApi.Models
{
    [Table("mybic_user", Schema = "dbo")]
    public class User
    {
        [Key]
        [Column("id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Column("username")]
        public string Username { get; set; } = string.Empty; // nvarchar(50) -> string
        [Column("passwordHash")]
        public string PasswordHash { get; set; } = string.Empty; // nvarchar(256) -> string
        [Column("Role")]
        public string Role { get; set; } = string.Empty; // nvarchar(50) -> string
        [Column("email")]
        public string? Email { get; set; } // nvarchar(100) -> string
        [Column("created_at")]
        public DateTime CreatedAt { get; set; } // datetime -> DateTime?
        [Column("full_name")]
        public string? FullName { get; set; } // nvarchar(100) -> string
        [Column("RefreshToken")]
        public string? RefreshToken { get; set; } // nvarchar(256) -> string
        [Column("RefreshTokenExpiryTime")]
        public DateTime? RefreshTokenExpiryTime { get; set; } // datetime -> DateTime?
    }
}