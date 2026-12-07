using System.ComponentModel.DataAnnotations;

namespace BIC_be.Dtos;

public class RefreshTokenRequestDto
{
    [Range(1, int.MaxValue)]
    public int UserId { get; set; }

    [Required]
    public string RefreshToken { get; set; } = string.Empty;
}
