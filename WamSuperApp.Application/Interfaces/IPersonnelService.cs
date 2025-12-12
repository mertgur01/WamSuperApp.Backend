using WamSuperApp.Application.DTOs.Personnel;

namespace WamSuperApp.Application.Interfaces;

public interface IPersonnelService
{
    Task<PersonnelDto?> GetByIdAsync(int id);
    Task<IEnumerable<PersonnelDto>> GetAllAsync();
    Task<int> CreateAsync(CreatePersonnelRequest request);
}
