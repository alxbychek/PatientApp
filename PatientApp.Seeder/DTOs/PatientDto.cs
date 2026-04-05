namespace PatientApp.Seeder.DTOs;

public class PatientDto
{
    public NameDto Name { get; set; } = null!;
    public int Gender { get; set; }
    public DateTime BirthDate { get; set; }
    public bool Active { get; set; }
}
