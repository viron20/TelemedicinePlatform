using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TelemedicinePlatform.Models;

namespace TelemedicinePlatform.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Patient> Patients { get; set; }
        public DbSet<HealthWorker> HealthWorkers { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<ConsultationRecord> ConsultationRecords { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<HealthTip> HealthTips { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configure relationships
            builder.Entity<Patient>()
                .HasOne(p => p.User)
                .WithOne(u => u.Patient)
                .HasForeignKey<Patient>(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<HealthWorker>()
                .HasOne(h => h.User)
                .WithOne(u => u.HealthWorker)
                .HasForeignKey<HealthWorker>(h => h.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Appointment>()
                .HasOne(a => a.Patient)
                .WithMany(p => p.Appointments)
                .HasForeignKey(a => a.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Appointment>()
                .HasOne(a => a.HealthWorker)
                .WithMany(h => h.Appointments)
                .HasForeignKey(a => a.HealthWorkerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ConsultationRecord>()
                .HasOne(c => c.Patient)
                .WithMany(p => p.Consultations)
                .HasForeignKey(c => c.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ConsultationRecord>()
                .HasOne(c => c.HealthWorker)
                .WithMany(h => h.Consultations)
                .HasForeignKey(c => c.HealthWorkerId)
                .OnDelete(DeleteBehavior.Restrict);

            // SQLite doesn't support certain data types, configure them
            if (Database.ProviderName == "Microsoft.EntityFrameworkCore.Sqlite")
            {
                // For SQLite, DateTime properties need to be configured
                builder.Entity<Appointment>()
                    .Property(a => a.AppointmentDate)
                    .HasConversion(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

                builder.Entity<ConsultationRecord>()
                    .Property(c => c.ConsultationDate)
                    .HasConversion(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
            }

            // Indexes for performance
            builder.Entity<Appointment>()
                .HasIndex(a => a.AppointmentDate);

            builder.Entity<Appointment>()
                .HasIndex(a => a.Status);

            builder.Entity<Patient>()
                .HasIndex(p => p.Email);

            builder.Entity<Patient>()
                .HasIndex(p => p.ContactNumber);
        }
    }
}