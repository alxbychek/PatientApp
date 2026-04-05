using PatientApp.Domain.Enums;

namespace PatientApp.Application.DTOs;

public class UpdatePatientDto
{
    public UpdateNameDto? Name { get; set; }
    public Gender? Gender { get; set; }
    public DateTime? BirthDate { get; set; }
    public bool? Active { get; set; }
}
