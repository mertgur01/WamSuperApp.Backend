using WamSuperApp.Application.DTOs.Auth;
using WamSuperApp.Application.Interfaces.Auth;

namespace WamSuperApp.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtAuthService _jwtAuthService;

    public AuthService(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IJwtAuthService jwtAuthService)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtAuthService = jwtAuthService;
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        var user = await _userRepository.GetByUsernameAsync(request.Username);

        if (user == null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedAccessException("Invalid username or password");
        }

        var token = _jwtAuthService.GenerateToken(user);

        return new LoginResponse
        {
            Token = token,
            Username = user.Username,
            Role = user.Role
        };
    }
}
