using FeedbackSpark.Core.DTOs;

namespace FeedbackSpark.Core.Interfaces;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request);
    Task<AuthResponse> LoginAsync(LoginRequest request);
    Task<bool> ForgotPasswordAsync(ForgotPasswordRequest request);
    Task<bool> ResetPasswordAsync(ResetPasswordRequest request);
    Task<bool> ValidateTokenAsync(string token);
    string GenerateJwtToken(Guid userId, string email);
}
