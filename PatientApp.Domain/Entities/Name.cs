namespace PatientApp.Domain.Entities;

public class Name
{
    public string? Use { get; set; }
    public string Family { get; set; } = null!;
    public List<string>? Given { get; set; }
}
