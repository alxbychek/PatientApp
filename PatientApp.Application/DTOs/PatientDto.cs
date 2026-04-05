using PatientApp.Domain.Entities;
using PatientApp.Domain.Enums;

namespace PatientApp.Application.DTOs;

public record PatientDto
{
    public Name Name { get; set; } = null!;
    public Gender Gender { get; set; }
    public DateTime BirthDate { get; set; }
    public bool Active { get; set; } = true;
}
