namespace PatientApp.Application.DTOs;

public record UpdateNameDto
{
    public string? Use { get; set; }
    public string? Family { get; set; }
    public List<string>? Given { get; set; }
}
