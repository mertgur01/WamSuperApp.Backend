using WamSuperApp.Domain.Entities;

namespace WamSuperApp.Application.Interfaces.Auth;

public interface IUserRepository
{
    Task<User?> GetByUsernameAsync(string username);
    Task<User?> GetByIdAsync(int id);
    Task<int> CreateAsync(User user);
}
