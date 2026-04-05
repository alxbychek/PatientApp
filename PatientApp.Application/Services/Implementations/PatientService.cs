using PatientApp.Application.DTOs;
using PatientApp.Application.Helpers;
using PatientApp.Application.Services.Interfaces;
using PatientApp.Domain.Entities;
using PatientApp.Infrastructure.Repositories.Interfaces;

namespace PatientApp.Application.Services.Implementations;

public class PatientService : IPatientService
{
    private readonly IPatientRepository _repository;

    public PatientService(IPatientRepository repository)
    {
        _repository = repository;
    }

    public async Task<PatientResponseDto?> GetByIdAsync(Guid id)
    {
        var patient = await _repository.GetByIdAsync(id);
        return patient == null ? null : MapToResponseDto(patient);
    }

    public async Task<IEnumerable<PatientResponseDto>> GetAllAsync()
    {
        var patients = await _repository.GetAllAsync();
        return patients.Select(MapToResponseDto);
    }


public async Task<IEnumerable<PatientResponseDto>> SearchByBirthDateAsync(string? dateParam)
{
    if (string.IsNullOrWhiteSpace(dateParam))
        return await GetAllAsync();

    var (prefix, start, end) = FhirDateParser.Parse(dateParam);

    var patients = await _repository.SearchByBirthDateAsync(prefix, start, end);
    return patients.Select(MapToResponseDto);
}

public async Task<PatientResponseDto> CreateAsync(PatientDto patientDto)
    {
        var patient = new Patient
        {
            Name = patientDto.Name,
            Gender = patientDto.Gender,
            BirthDate = patientDto.BirthDate,
            Active = patientDto.Active
        };

        var createdPatient = await _repository.CreateAsync(patient);
        return MapToResponseDto(createdPatient);
    }

    public async Task<PatientResponseDto?> UpdateAsync(Guid id, UpdatePatientDto updatePatientDto)
    {
        var existingPatient = await _repository.GetByIdAsync(id);
        if (existingPatient == null) return null;

        if (updatePatientDto.Name is not null)
        {
            existingPatient.Name.Use = updatePatientDto.Name.Use ?? existingPatient.Name.Use;
            existingPatient.Name.Family = updatePatientDto.Name.Family ?? existingPatient.Name.Family;
            existingPatient.Name.Given = updatePatientDto.Name.Given ?? existingPatient.Name.Given;
        }

        existingPatient.Gender = updatePatientDto.Gender ?? existingPatient.Gender;
        existingPatient.BirthDate = updatePatientDto.BirthDate ?? existingPatient.BirthDate;
        existingPatient.Active = updatePatientDto.Active ?? existingPatient.Active;

        var updatedPatient = await _repository.UpdateAsync(existingPatient);
        return MapToResponseDto(updatedPatient);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        return await _repository.DeleteAsync(id);
    }

    private PatientResponseDto MapToResponseDto(Patient patient)
    {
        return new PatientResponseDto
        {
            Id = patient.Id,
            Name = patient.Name,
            Gender = patient.Gender.ToString(),
            BirthDate = patient.BirthDate,
            Active = patient.Active
        };
    }
}
