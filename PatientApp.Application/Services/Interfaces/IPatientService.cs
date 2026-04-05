using PatientApp.Application.DTOs;

namespace PatientApp.Application.Services.Interfaces;

public interface IPatientService
{
    Task<PatientResponseDto?> GetByIdAsync(Guid id);
    Task<IEnumerable<PatientResponseDto>> GetAllAsync();
    Task<IEnumerable<PatientResponseDto>> SearchByBirthDateAsync(string? dateParam);
    Task<PatientResponseDto> CreateAsync(PatientDto patientDto);
    Task<PatientResponseDto?> UpdateAsync(Guid id, UpdatePatientDto patientDto);
    Task<bool> DeleteAsync(Guid id);
}