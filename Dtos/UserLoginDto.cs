using System.ComponentModel.DataAnnotations;

namespace BIC_be.Dtos;

public class UserDto
{
    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}
