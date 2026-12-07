using BIC_be.Dtos;
using BIC_be.Service.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MyInsuranceApi.Data;
using MyInsuranceApi.Models;

namespace BIC_be.Service;

public class UserService(
    ApplicationDbContext context,
    IPasswordHasher<User> passwordHasher,
    ILogger<UserService> logger) : IUserService
{
    public async Task<bool> UpdateUserInfoAsync(
        int targetUserId,
        UserInfoChange dto,
        int requesterUserId,
        bool isAdmin,
        CancellationToken ct = default)
    {
        if (!isAdmin && targetUserId != requesterUserId)
        {
            throw new UnauthorizedAccessException(
                "Bạn không có quyền thay đổi thông tin người dùng khác.");
        }

        var user = await context.Users.FindAsync([targetUserId], ct);
        if (user is null)
        {
            return false;
        }

        if (await context.Users.AnyAsync(u => u.Username == dto.Username && u.Id != targetUserId, ct))
        {
            throw new ArgumentException("Username already exists.");
        }

        user.FullName = dto.FullName;
        user.Email = dto.Email;
        user.Username = dto.Username;

        if (!string.IsNullOrWhiteSpace(dto.NewPassword))
        {
            user.PasswordHash = passwordHasher.HashPassword(user, dto.NewPassword);
        }

        await context.SaveChangesAsync(ct);
        logger.LogInformation("Updated user info for user {UserId}", targetUserId);
        return true;
    }
}
