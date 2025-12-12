using WamSuperApp.Domain.Entities;

namespace WamSuperApp.Application.Interfaces;

public interface IPersonnelRepository
{
    Task<Personnel?> GetByIdAsync(int id);
    Task<IEnumerable<Personnel>> GetAllAsync();
    Task<int> CreateAsync(Personnel personnel);
    Task UpdateAsync(Personnel personnel);
    Task DeleteAsync(int id);
}
