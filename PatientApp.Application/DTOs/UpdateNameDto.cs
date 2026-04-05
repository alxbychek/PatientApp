namespace PatientApp.Application.DTOs;

public class UpdateNameDto
{
    public string? Use { get; set; }
    public string? Family { get; set; }
    public List<string>? Given { get; set; }
}
