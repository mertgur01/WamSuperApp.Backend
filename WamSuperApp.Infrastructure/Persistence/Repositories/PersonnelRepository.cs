using Microsoft.EntityFrameworkCore;
using WamSuperApp.Application.Interfaces;
using WamSuperApp.Domain.Entities;
using WamSuperApp.Infrastructure.Persistence;

namespace WamSuperApp.Infrastructure.Persistence.Repositories;

public class PersonnelRepository : IPersonnelRepository
{
    private readonly AppDbContext _context;

    public PersonnelRepository(AppDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<Personnel?> GetByIdAsync(int id)
    {
        return await _context.Personnels
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<IEnumerable<Personnel>> GetAllAsync()
    {
        return await _context.Personnels
            .OrderBy(p => p.LastName)
            .ThenBy(p => p.FirstName)
            .ToListAsync();
    }

    public async Task<int> CreateAsync(Personnel personnel)
    {
        _context.Personnels.Add(personnel);
        await _context.SaveChangesAsync();
        return personnel.Id;
    }

    public async Task UpdateAsync(Personnel personnel)
    {
        _context.Personnels.Update(personnel);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var personnel = await GetByIdAsync(id);
        if (personnel != null)
        {
            _context.Personnels.Remove(personnel);
            await _context.SaveChangesAsync();
        }
    }
}
