using BIC_be.Dtos;
using MyInsuranceApi.Models;

namespace BIC_be.Service.Interfaces;

public interface IAuthService
{
    Task<User?> RegisterAsync(UserRegisterDto request, CancellationToken ct = default);
    Task<TokenResponseDto?> LoginAsync(UserDto request, CancellationToken ct = default);
    Task<TokenResponseDto?> RefreshTokenAsync(RefreshTokenRequestDto request, CancellationToken ct = default);
}
