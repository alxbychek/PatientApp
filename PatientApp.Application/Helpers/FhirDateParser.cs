using System.Globalization;

namespace PatientApp.Application.Helpers;

public static class FhirDateParser
{
    private static readonly string[] Prefixes =
        { "eq", "ne", "lt", "le", "gt", "ge", "sa", "eb", "ap" };

    public static (string Prefix, DateTime Start, DateTime End) Parse(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            throw new ArgumentException("Birth date search parameter is required.");

        var prefix = "eq";
        var datePart = input;

        foreach (var p in Prefixes)
        {
            if (input.StartsWith(p, StringComparison.OrdinalIgnoreCase))
            {
                prefix = p.ToLower();
                datePart = input[p.Length..];
                break;
            }
        }

        datePart = datePart.Trim();

        if (string.IsNullOrWhiteSpace(datePart))
            throw new ArgumentException("Date value is missing.");

        return datePart.Length switch
        {
            4 => ParseYear(prefix, datePart),
            7 => ParseMonth(prefix, datePart),
            10 => ParseDay(prefix, datePart),
            _ => throw new ArgumentException("Invalid date format. Use yyyy, yyyy-MM, or yyyy-MM-dd.")
        };
    }

    private static (string Prefix, DateTime Start, DateTime End) ParseYear(string prefix, string datePart)
    {
        if (!DateTime.TryParseExact(datePart, "yyyy", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var year))
        {
            throw new ArgumentException("Invalid year format. Expected yyyy.");
        }

        var start = new DateTime(year.Year, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var end = new DateTime(year.Year, 12, 31, 23, 59, 59, 999, DateTimeKind.Utc).AddTicks(9999);

        return (prefix, start, end);
    }

    private static (string Prefix, DateTime Start, DateTime End) ParseMonth(string prefix, string datePart)
    {
        if (!DateTime.TryParseExact(datePart, "yyyy-MM", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var month))
        {
            throw new ArgumentException("Invalid month format. Expected yyyy-MM.");
        }

        var start = new DateTime(month.Year, month.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var end = start.AddMonths(1).AddTicks(-1);

        return (prefix, start, end);
    }

    private static (string Prefix, DateTime Start, DateTime End) ParseDay(string prefix, string datePart)
    {
        if (!DateTime.TryParseExact(datePart, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var day))
        {
            throw new ArgumentException("Invalid date format. Expected yyyy-MM-dd.");
        }

        var start = new DateTime(day.Year, day.Month, day.Day, 0, 0, 0, DateTimeKind.Utc);
        var end = start.AddDays(1).AddTicks(-1);

        return (prefix, start, end);
    }
}
