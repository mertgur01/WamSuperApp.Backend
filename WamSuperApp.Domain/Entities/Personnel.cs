using System;

namespace WamSuperApp.Domain.Entities;

public class Personnel
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string JobStatus { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
}
