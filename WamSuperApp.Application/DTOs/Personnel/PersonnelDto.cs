namespace WamSuperApp.Application.DTOs.Personnel;

public class PersonnelDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string JobStatus { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
}
