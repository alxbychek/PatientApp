namespace PatientApp.Seeder.DTOs;

public record NameDto
{
    public string? Use { get; set; }
    public string Family { get; set; } = null!;
    public List<string>? Given { get; set; }
}
