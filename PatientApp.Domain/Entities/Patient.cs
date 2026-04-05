using PatientApp.Domain.Enums;

namespace PatientApp.Domain.Entities;

public class Patient
{
    public Guid Id { get; set; }
    public Name Name { get; set; } = null!;
    public Gender Gender { get; set; }
    public DateTime BirthDate { get; set; }
    public bool Active { get; set; }
}
