using Microsoft.AspNetCore.Mvc;
using PatientApp.Application.DTOs;
using PatientApp.Application.Services.Interfaces;
using Swashbuckle.AspNetCore.Annotations;

namespace PatientApp.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class PatientsController : ControllerBase
{
    private readonly IPatientService _patientService;

    public PatientsController(IPatientService patientService)
    {
        _patientService = patientService;
    }

    /// <summary>
    /// Get all patients
    /// </summary>
    [HttpGet]
    [SwaggerOperation(Summary = "Get all patients")]
    [ProducesResponseType(typeof(IEnumerable<PatientResponseDto>), 200)]
    public async Task<IActionResult> GetAll()
    {
        var patients = await _patientService.GetAllAsync();
        return Ok(patients);
    }

    /// <summary>
    /// Get patient by ID
    /// </summary>
    [HttpGet("{id}")]
    [SwaggerOperation(Summary = "Get patient by ID")]
    [ProducesResponseType(typeof(PatientResponseDto), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var patient = await _patientService.GetByIdAsync(id);
        if (patient == null)
            return NotFound();

        return Ok(patient);
    }

    /// <summary>
    /// Search patients by birth date with FHIR prefixes
    /// </summary>
    /// <remarks>
    /// Supported prefixes: eq, ne, lt, le, gt, ge, sa, eb, ap
    /// Example: /api/patients/search?birthDate=eq2024-01-13
    ///          /api/patients/search?birthDate=gt2024-01-01
    /// </remarks>
    [HttpGet("search")]
    [SwaggerOperation(Summary = "Search patients by birth date")]
    [ProducesResponseType(typeof(IEnumerable<PatientResponseDto>), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Search([FromQuery] string birthDate)
    {
        try
        {
            var patients = await _patientService.SearchByBirthDateAsync(birthDate);
            return Ok(patients);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Create new patient
    /// </summary>
    [HttpPost]
    [SwaggerOperation(Summary = "Create new patient")]
    [ProducesResponseType(typeof(PatientResponseDto), 201)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> Create([FromBody] PatientDto patientDto)
    {
        try
        {
            var createdPatient = await _patientService.CreateAsync(patientDto);
            return CreatedAtAction(nameof(GetById), new { id = createdPatient.Id }, createdPatient);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Update existing patient
    /// </summary>
    [HttpPatch("{id:guid}")]
    [SwaggerOperation(Summary = "Update existing patient")]
    [ProducesResponseType(typeof(PatientResponseDto), 200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(400)]
    public async Task<ActionResult<PatientResponseDto>> Patch(Guid id, [FromBody] UpdatePatientDto dto)
    {
        var updatedPatient = await _patientService.UpdateAsync(id, dto);

        if (updatedPatient == null)
            return NotFound();

        return Ok(updatedPatient);
    }

    /// <summary>
    /// Delete patient
    /// </summary>
    [HttpDelete("{id}")]
    [SwaggerOperation(Summary = "Delete patient")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deletedPatient = await _patientService.DeleteAsync(id);
        if (!deletedPatient)
            return NotFound();

        return NoContent();
    }
}
