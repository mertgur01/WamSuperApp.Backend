using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WamSuperApp.Application.DTOs.Personnel;
using WamSuperApp.Application.Interfaces;

namespace WamSuperApp.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/personnels")]
public class PersonnelController : ControllerBase
{
    private readonly IPersonnelService _personnelService;
    private readonly ILogger<PersonnelController> _logger;

    public PersonnelController(
        IPersonnelService personnelService,
        ILogger<PersonnelController> logger)
    {
        _personnelService = personnelService ?? throw new ArgumentNullException(nameof(personnelService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Get personnel by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(PersonnelDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PersonnelDto>> GetById(int id)
    {
        _logger.LogInformation("GET api/personnels/{Id} called", id);

        var personnel = await _personnelService.GetByIdAsync(id);
        
        if (personnel == null)
        {
            return NotFound(new { message = $"Personnel with ID {id} not found" });
        }

        return Ok(personnel);
    }

    /// <summary>
    /// Get all personnel
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<PersonnelDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<PersonnelDto>>> GetAll()
    {
        _logger.LogInformation("GET api/personnels called");

        var personnels = await _personnelService.GetAllAsync();
        return Ok(personnels);
    }

    /// <summary>
    /// Create new personnel
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<int>> Create([FromBody] CreatePersonnelRequest request)
    {
        _logger.LogInformation("POST api/personnels called");

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var id = await _personnelService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id }, new { id });
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Invalid request");
            return BadRequest(new { message = ex.Message });
        }
    }
}
