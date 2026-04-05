using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PatientApp.Domain.Entities;
using System.Text.Json;

namespace PatientApp.Infrastructure.Configurations;

public class PatientConfiguration : IEntityTypeConfiguration<Patient>
{
    public void Configure(EntityTypeBuilder<Patient> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .ValueGeneratedOnAdd();

        builder.Property(p => p.Gender)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(p => p.BirthDate)
            .IsRequired();

        builder.Property(p => p.Active)
            .IsRequired();

        builder.OwnsOne(p => p.Name, name =>
        {
            name.Property(n => n.Use)
                .HasMaxLength(50)
                .HasColumnName("NameUse");

            name.Property(n => n.Family)
                .HasMaxLength(100)
                .IsRequired()
                .HasColumnName("NameFamily");

            name.Property(n => n.Given)
                .HasColumnType("jsonb")
                .HasColumnName("NameGiven")
                .HasConversion(
                    given => JsonSerializer.Serialize(given, (JsonSerializerOptions?)null),
                    json => JsonSerializer.Deserialize<List<string>>(json, (JsonSerializerOptions?)null) ?? new List<string>()
                )
                .Metadata.SetValueComparer(new ValueComparer<List<string>?>(
                    (c1, c2) => (c1 ?? new List<string>()).SequenceEqual(c2 ?? new List<string>()),
                    c => c == null ? 0 : c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
                    c => c == null ? null : c.ToList()
                ));
                    });
    }
}
