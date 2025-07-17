using System;

namespace BIC_be.Dtos;

public class UserInfoChange
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;

}
