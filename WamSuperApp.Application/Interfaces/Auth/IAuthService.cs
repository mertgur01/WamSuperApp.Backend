using WamSuperApp.Application.DTOs.Auth;

namespace WamSuperApp.Application.Interfaces.Auth;

public interface IAuthService
{
    Task<LoginResponse> LoginAsync(LoginRequest request);
}
