using Microsoft.EntityFrameworkCore;
using PatientApp.Domain.Entities;
using PatientApp.Infrastructure.Repositories.Interfaces;

namespace PatientApp.Infrastructure.Repositories.Implementations;

public class PatientRepository : IPatientRepository
{
    private readonly PatientAppDbContext _context;

    public PatientRepository(PatientAppDbContext context)
    {
        _context = context;
    }

    public async Task<Patient?> GetByIdAsync(Guid id)
    {
        return await _context.Patients.FindAsync(id);
    }

    public async Task<IEnumerable<Patient>> GetAllAsync()
    {
        return await _context.Patients.ToListAsync();
    }

    public async Task<IEnumerable<Patient>> SearchByBirthDateAsync(string prefix, DateTime start, DateTime end)
    {
        var query = _context.Patients.AsQueryable();

        switch (prefix.ToLower())
        {
            case "eq":
                query = query.Where(p => p.BirthDate >= start && p.BirthDate <= end);
                break;

            case "ne":
                query = query.Where(p => p.BirthDate < start || p.BirthDate > end);
                break;

            case "lt":
                query = query.Where(p => p.BirthDate < start);
                break;

            case "le":
                query = query.Where(p => p.BirthDate <= end);
                break;

            case "gt":
                query = query.Where(p => p.BirthDate > end);
                break;

            case "ge":
                query = query.Where(p => p.BirthDate >= start);
                break;

            case "sa":
                query = query.Where(p => p.BirthDate > end);
                break;

            case "eb":
                query = query.Where(p => p.BirthDate < start);
                break;

            case "ap":
                var range = end - start;
                var tolerance = range == TimeSpan.Zero
                    ? TimeSpan.FromDays(2)
                    : TimeSpan.FromTicks((long)(range.Ticks * 0.1));

                var approxStart = start - tolerance;
                var approxEnd = end + tolerance;

                query = query.Where(p => p.BirthDate >= approxStart && p.BirthDate <= approxEnd);
                break;

            default:
                throw new ArgumentException($"Unsupported prefix '{prefix}'.");
        }

        return await query.ToListAsync();
    }

    public async Task<Patient> CreateAsync(Patient patient)
    {
        _context.Patients.Add(patient);
        await _context.SaveChangesAsync();
        return patient;
    }

    public async Task<Patient> UpdateAsync(Patient patient)
    {
        _context.Patients.Update(patient);
        await _context.SaveChangesAsync();
        return patient;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var patient = await GetByIdAsync(id);
        if (patient == null) return false;

        _context.Patients.Remove(patient);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ExistsAsync(Guid id)
    {
        return await _context.Patients.AnyAsync(p => p.Id == id);
    }
}
