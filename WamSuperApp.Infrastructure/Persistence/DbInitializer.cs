using WamSuperApp.Application.Interfaces.Auth;
using WamSuperApp.Domain.Entities;

namespace WamSuperApp.Infrastructure.Persistence;

public class DbInitializer
{
    private readonly AppDbContext _context;
    private readonly IPasswordHasher _passwordHasher;

    public DbInitializer(AppDbContext context, IPasswordHasher passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }

    public async Task SeedAsync()
    {
        // Ensure database is created
        await _context.Database.EnsureCreatedAsync();

        // Seed Users
        if (!_context.Users.Any())
        {
            var adminUser = new User
            {
                Username = "admin",
                PasswordHash = _passwordHasher.Hash("admin123"),
                Role = "Admin",
                StoreId = null
            };

            var hrUser = new User
            {
                Username = "hr",
                PasswordHash = _passwordHasher.Hash("hr123"),
                Role = "HR",
                StoreId = null
            };

            _context.Users.AddRange(adminUser, hrUser);
            await _context.SaveChangesAsync();
        }

        // Seed Personnel
        if (!_context.Personnels.Any())
        {
            var personnel = new Personnel
            {
                FirstName = "John",
                LastName = "Doe",
                Email = "john.doe@example.com",
                JobStatus = "Active",
                StartDate = DateTime.UtcNow.AddYears(-1)
            };

            _context.Personnels.Add(personnel);
            await _context.SaveChangesAsync();
        }
    }
}
