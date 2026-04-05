using PatientApp.Domain.Entities;

namespace PatientApp.Application.DTOs;

public class PatientResponseDto
{
    public Guid Id { get; set; }
    public Name Name { get; set; } = null!;
    public string Gender { get; set; } = null!;
    public DateTime BirthDate { get; set; }
    public bool Active { get; set; }
}
