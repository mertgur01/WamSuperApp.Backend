using Microsoft.Extensions.Logging;
using WamSuperApp.Application.DTOs.Personnel;
using WamSuperApp.Application.Interfaces;
using WamSuperApp.Domain.Entities;

namespace WamSuperApp.Application.Services;

public class PersonnelService : IPersonnelService
{
    private readonly IPersonnelRepository _personnelRepository;
    private readonly ICacheService? _cacheService;
    private readonly ILogger<PersonnelService>? _logger;

    public PersonnelService(
        IPersonnelRepository personnelRepository,
        ICacheService? cacheService = null,
        ILogger<PersonnelService>? logger = null)
    {
        _personnelRepository = personnelRepository ?? throw new ArgumentNullException(nameof(personnelRepository));
        _cacheService = cacheService;
        _logger = logger;
    }

    public async Task<PersonnelDto?> GetByIdAsync(int id)
    {
        _logger?.LogInformation("Getting personnel with ID: {Id}", id);

        // Try to get from cache first
        var cacheKey = $"personnel_{id}";
        var cachedPersonnel = _cacheService?.Get<PersonnelDto>(cacheKey);
        if (cachedPersonnel != null)
        {
            _logger?.LogInformation("Personnel found in cache");
            return cachedPersonnel;
        }

        // Get from repository
        var personnel = await _personnelRepository.GetByIdAsync(id);
        if (personnel == null)
        {
            _logger?.LogWarning("Personnel with ID {Id} not found", id);
            return null;
        }

        // Map to DTO
        var dto = MapToDto(personnel);

        // Cache the result
        _cacheService?.Set(cacheKey, dto, TimeSpan.FromMinutes(10));

        return dto;
    }

    public async Task<IEnumerable<PersonnelDto>> GetAllAsync()
    {
        _logger?.LogInformation("Getting all personnel");

        var personnels = await _personnelRepository.GetAllAsync();
        return personnels.Select(MapToDto);
    }

    public async Task<int> CreateAsync(CreatePersonnelRequest request)
    {
        _logger?.LogInformation("Creating new personnel: {Email}", request.Email);

        // Basic business rule: validate email
        if (string.IsNullOrWhiteSpace(request.Email) || !request.Email.Contains('@'))
        {
            throw new ArgumentException("Invalid email address", nameof(request.Email));
        }

        // Map request to entity
        var personnel = new Personnel
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            JobStatus = request.JobStatus,
            StartDate = request.StartDate
        };

        // Create in repository
        var id = await _personnelRepository.CreateAsync(personnel);

        _logger?.LogInformation("Personnel created with ID: {Id}", id);

        return id;
    }

    private static PersonnelDto MapToDto(Personnel personnel)
    {
        return new PersonnelDto
        {
            Id = personnel.Id,
            FirstName = personnel.FirstName,
            LastName = personnel.LastName,
            Email = personnel.Email,
            JobStatus = personnel.JobStatus,
            StartDate = personnel.StartDate
        };
    }
}
