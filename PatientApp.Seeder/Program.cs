using System.Net.Http.Json;
using Bogus;
using PatientApp.Seeder.DTOs;

var apiUrl = Environment.GetEnvironmentVariable("PATIENT_API_URL")
             ?? "http://localhost:7016/";

var handler = new HttpClientHandler
{
    ServerCertificateCustomValidationCallback =
        HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
};

using var httpClient = new HttpClient(handler)
{
    BaseAddress = new Uri(apiUrl)
};

var genders = new[] { 1, 2, 3, 4 };
var usings = new[] { "official", "non-official" };

Console.WriteLine("Waiting for API...");

await WaitForApiAsync(httpClient);

Console.WriteLine("API is ready. Creating 100 patients...");

var faker = new Faker<PatientDto>()
    .RuleFor(p => p.Name, f => new NameDto
    {
        Use = f.PickRandom(usings),
        Family = f.Name.LastName(),
        Given = new List<string> { f.Name.FirstName(), f.Name.FirstName() }
    })
    .RuleFor(p => p.Gender, f => f.PickRandom(genders))
    .RuleFor(p => p.BirthDate, f => f.Date.Past(2).ToUniversalTime())
    .RuleFor(p => p.Active, f => f.Random.Bool());

var patients = faker.Generate(100);

Console.WriteLine("Creating 100 patients...");

int success = 0;
int failed = 0;

foreach (var patient in patients)
{
    try
    {
        var response = await httpClient.PostAsJsonAsync("api/Patients", patient);

        if (response.IsSuccessStatusCode)
        {
            success++;
            Console.WriteLine($"[OK] Created patient #{success}");
        }
        else
        {
            failed++;
            var error = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"[FAIL] Status: {(int)response.StatusCode} | {error}");
        }
    }
    catch (Exception ex)
    {
        failed++;
        Console.WriteLine($"[EXCEPTION] {ex.Message}");
    }
}

Console.WriteLine($"Done. Success: {success}, Failed: {failed}");

static async Task WaitForApiAsync(HttpClient httpClient)
{
    const int maxAttempts = 15;

for (int attempt = 1; attempt <= maxAttempts; attempt++)
{
    try
    {
        var response = await httpClient.GetAsync("api/Patients");
        Console.WriteLine($"Health check attempt {attempt}: {(int)response.StatusCode}");

        if (response.IsSuccessStatusCode)
        {
            return;
        }
    }
    catch
    {
        // ignore and retry
    }

    Console.WriteLine($"API not ready yet... attempt {attempt}/{maxAttempts}");
    await Task.Delay(3000);
}

throw new Exception("API did not become ready in time.");
}
