using CleanArchitectureIdentityTemplate.Application.DTOs;
using CleanArchitectureIdentityTemplate.Application.ResultModels;

namespace CleanArchitectureIdentityTemplate.Application.Auth
{
    public interface IAuthService
    {
        Task<Result<AuthResponse>> RegisterAsync(RegisterDto registerDto, string platform);
        Task<Result<AuthResponse>> LoginAsync(LoginDto loginDto, string platform);
        Task<Result<AuthResponse>> RefreshTokenAsync(string refreshToken);
        Task<bool> RevokeRefreshTokenAsync(string refreshToken);

        Task<Result<AuthResponse>> VerifyTwoFactorAsync(TwoFactorDto twoFactorDto, string platform);
        Task<Result<AuthResponse>> SetupTwoFactorAsync(string userId);
        Task<Result<AuthResponse>> EnableTwoFactorAsync(string userId, VerifyTwoFactorDto model);
        Task<Result<AuthResponse>> DisableTwoFactorAsync(string userId);
    }
}
