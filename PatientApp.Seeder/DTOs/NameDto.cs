namespace PatientApp.Seeder.DTOs;

public class NameDto
{
    public string? Use { get; set; }
    public string Family { get; set; } = null!;
    public List<string>? Given { get; set; }
}
