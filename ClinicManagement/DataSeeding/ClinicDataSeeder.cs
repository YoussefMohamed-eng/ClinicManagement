using ClinicManagement.Contexts;
using ClinicManagement.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ClinicManagement.DataSeeding
{
    public static class ClinicDataSeeder
    {
        public static async Task SeedAsync(ClinicDbContext dbContext,string filesPath,ILogger logger , CancellationToken ct= default)
        {
            if(!await dbContext.Clinics.AnyAsync(ct))
            {
                var clinics = LoadFromJson<Clinic>(filesPath, "clinics.json");
                dbContext.Clinics.AddRange(clinics);
                logger.LogInformation($"Seeded {clinics.Count} clinics");
            }
            if (dbContext.ChangeTracker.HasChanges())
                await dbContext.SaveChangesAsync(ct);

           
            if (!await dbContext.Doctors.AnyAsync(ct))
            {
                var clinicIds = await dbContext.Clinics.Select(c => c.Id).ToListAsync(ct);
                var doctors = LoadFromJson<Doctor>(filesPath, "doctors.json")
                    .Where(d => clinicIds.Contains(d.ClinicId))
                    .ToList();
                dbContext.Doctors.AddRange(doctors);
                await dbContext.SaveChangesAsync(ct);
                logger.LogInformation($"Seeded {doctors.Count} doctors");
            }

        }
        private static List<T> LoadFromJson<T>(string folder , string fileName)
        {
            var path = Path.Combine(folder, fileName);
            if (!File.Exists(path))
                throw new FileNotFoundException($"Seed file not found : {path}");


            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            options.Converters.Add(new JsonStringEnumConverter());
            return JsonSerializer.Deserialize<List<T>>(File.ReadAllText(path), options) ?? [];
        }
    }
}
