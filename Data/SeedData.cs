using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TelemedicinePlatform.Models;

namespace TelemedicinePlatform.Data
{
    public static class SeedData
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            using var context = new ApplicationDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>());

            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // Ensure database is created
            await context.Database.EnsureCreatedAsync();

            // Create roles
            string[] roles = { "Admin", "HealthWorker", "Patient" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // Create Admin user
            var adminEmail = "admin@telemedicine.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "System Administrator",
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, "Admin@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            // Create sample Health Worker
            var workerEmail = "dr.santos@telemedicine.com";
            var workerUser = await userManager.FindByEmailAsync(workerEmail);
            if (workerUser == null)
            {
                workerUser = new ApplicationUser
                {
                    UserName = workerEmail,
                    Email = workerEmail,
                    FullName = "Dr. Maria Santos",
                    Address = "Barangay Health Center",
                    DateOfBirth = new DateTime(1985, 5, 15),
                    Gender = "Female",
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(workerUser, "Worker@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(workerUser, "HealthWorker");

                    // Create HealthWorker record
                    var healthWorker = new HealthWorker
                    {
                        UserId = workerUser.Id,
                        FullName = "Dr. Maria Santos",
                        Specialization = "General Medicine",
                        ContactNumber = "09123456789",
                        Email = workerEmail,
                        AvailabilityStatus = true,
                        LicenseNumber = "LIC-2024-001",
                        YearsOfExperience = 10,
                        CreatedAt = DateTime.UtcNow
                    };

                    if (!context.HealthWorkers.Any(h => h.Email == workerEmail))
                    {
                        context.HealthWorkers.Add(healthWorker);
                    }
                }
            }

            // Create sample Patient
            var patientEmail = "juan.dela.cruz@example.com";
            var patientUser = await userManager.FindByEmailAsync(patientEmail);
            if (patientUser == null)
            {
                patientUser = new ApplicationUser
                {
                    UserName = patientEmail,
                    Email = patientEmail,
                    FullName = "Juan Dela Cruz",
                    Address = "Barangay San Isidro",
                    DateOfBirth = new DateTime(1990, 3, 20),
                    Gender = "Male",
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(patientUser, "Patient@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(patientUser, "Patient");

                    // Create Patient record
                    var patient = new Patient
                    {
                        UserId = patientUser.Id,
                        FullName = "Juan Dela Cruz",
                        Gender = "Male",
                        BirthDate = new DateTime(1990, 3, 20),
                        Address = "Barangay San Isidro",
                        ContactNumber = "09123456788",
                        Email = patientEmail,
                        EmergencyContact = "09123456787",
                        MedicalHistory = "No known allergies. Previously treated for mild hypertension.",
                        BloodType = "O+",
                        Weight = 70,
                        Height = 170,
                        CreatedAt = DateTime.UtcNow
                    };

                    if (!context.Patients.Any(p => p.Email == patientEmail))
                    {
                        context.Patients.Add(patient);
                    }
                }
            }

            // Add sample Health Tips
            if (!context.HealthTips.Any())
            {
                var healthTips = new List<HealthTip>
                {
                    new HealthTip { Title = "Stay Hydrated", Content = "Drink at least 8 glasses of water daily to maintain good health.", Category = "General", PublishedDate = DateTime.UtcNow, IsActive = true },
                    new HealthTip { Title = "Regular Exercise", Content = "30 minutes of moderate exercise daily can improve cardiovascular health.", Category = "Fitness", PublishedDate = DateTime.UtcNow, IsActive = true },
                    new HealthTip { Title = "Proper Hand Washing", Content = "Wash hands with soap for at least 20 seconds to prevent infections.", Category = "Hygiene", PublishedDate = DateTime.UtcNow, IsActive = true },
                    new HealthTip { Title = "Mental Health Matters", Content = "Take breaks, practice mindfulness, and talk to someone if you feel overwhelmed.", Category = "Mental Health", PublishedDate = DateTime.UtcNow, IsActive = true }
                };
                context.HealthTips.AddRange(healthTips);
            }

            await context.SaveChangesAsync();
        }
    }
}
