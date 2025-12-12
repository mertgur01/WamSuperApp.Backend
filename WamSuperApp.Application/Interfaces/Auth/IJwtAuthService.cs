using WamSuperApp.Domain.Entities;

namespace WamSuperApp.Application.Interfaces.Auth;

public interface IJwtAuthService
{
    string GenerateToken(User user);
}
