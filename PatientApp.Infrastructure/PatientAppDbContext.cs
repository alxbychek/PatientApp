using PatientApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace PatientApp.Infrastructure;

public class PatientAppDbContext : DbContext
{
    private PatientAppDbContext()
    { }
    public PatientAppDbContext(DbContextOptions<PatientAppDbContext> options)
        : base(options) { }

    public DbSet<Name> Names { get; set; } = null!;

    public DbSet<Patient> Patients { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        _ = modelBuilder.ApplyConfigurationsFromAssembly(typeof(PatientAppDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}
