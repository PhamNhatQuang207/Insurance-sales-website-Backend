using BIC_be.Dtos;

namespace BIC_be.Service.Interfaces;

public interface IUserService
{
    Task<bool> UpdateUserInfoAsync(int targetUserId, UserInfoChange dto, int requesterUserId, bool isAdmin, CancellationToken ct = default);
}
