using Microsoft.Extensions.Configuration;
using WamSuperApp.Application.Interfaces.Auth;
using WamSuperApp.Domain.Entities;

namespace WamSuperApp.Infrastructure.Persistence.Repositories;

public class ConfigUserRepository : IUserRepository
{
    private readonly IConfiguration _configuration;
    private readonly IPasswordHasher _passwordHasher;

    public ConfigUserRepository(IConfiguration configuration, IPasswordHasher passwordHasher)
    {
        _configuration = configuration;
        _passwordHasher = passwordHasher;
    }

    public Task<User?> GetByUsernameAsync(string username)
    {
        var users = _configuration.GetSection("HardcodedUsers").Get<List<ConfigUser>>();
        var configUser = users?.FirstOrDefault(u => u.Username == username);

        if (configUser == null)
        {
            return Task.FromResult<User?>(null);
        }

        // Map to Domain Entity
        // Note: We simulate a DB ID using hashcode or static counter if needed, or just 0 for now.
        // We hash the plain-text password from config so AuthService verification works.
        var user = new User
        {
            Id = 1, 
            Username = configUser.Username,
            PasswordHash = _passwordHasher.Hash(configUser.Password), // Hash it so Verify() succeeds
            Role = configUser.Role,
            StoreId = null
        };

        return Task.FromResult<User?>(user);
    }

    public Task<User?> GetByIdAsync(int id)
    {
        // Not strictly needed for Login, implementing dummy
        return Task.FromResult<User?>(null);
    }

    public Task<int> CreateAsync(User user)
    {
        throw new NotImplementedException("Cannot create users in Config-based mode.");
    }

    // Helper class for binding
    private class ConfigUser
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
}
