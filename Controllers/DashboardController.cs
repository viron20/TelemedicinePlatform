using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TelemedicinePlatform.Data;
using TelemedicinePlatform.Models;

namespace TelemedicinePlatform.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<DashboardController> _logger;

        public DashboardController(ApplicationDbContext context, ILogger<DashboardController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AdminDashboard()
        {
            return View();
        }

        [Authorize(Roles = "HealthWorker")]
        public async Task<IActionResult> HealthWorkerDashboard()
        {
            return View();
        }

        [Authorize(Roles = "Patient")]
        public async Task<IActionResult> PatientDashboard()
        {
            return View();
        }

        // API Endpoint for Admin Stats
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAdminStats()
        {
            var today = DateTime.Today;
            var startOfMonth = new DateTime(today.Year, today.Month, 1);

            var totalPatients = await _context.Patients.CountAsync();
            var totalAppointments = await _context.Appointments.CountAsync();
            var totalConsultations = await _context.ConsultationRecords.CountAsync();
            var activeHealthWorkers = await _context.HealthWorkers.CountAsync(h => h.AvailabilityStatus);
            var pendingAppointments = await _context.Appointments.CountAsync(a => a.Status == AppointmentStatus.Pending);
            var completedConsultations = await _context.ConsultationRecords.CountAsync();
            var completionRate = totalAppointments > 0 ? Math.Round((double)completedConsultations / totalAppointments * 100, 2) : 0;

            var monthlyData = await _context.Appointments
                .Where(a => a.AppointmentDate >= startOfMonth && a.AppointmentDate <= today)
                .GroupBy(a => a.AppointmentDate.Day)
                .Select(g => new { Day = g.Key, Count = g.Count() })
                .ToListAsync();

            var recentActivities = await _context.AuditLogs
                .OrderByDescending(a => a.Timestamp)
                .Take(10)
                .Select(a => new { a.UserId, a.Action, a.Entity, a.Timestamp })
                .ToListAsync();

            return Json(new
            {
                totalPatients,
                totalAppointments,
                totalConsultations,
                activeHealthWorkers,
                pendingAppointments,
                completedConsultations,
                completionRate,
                monthlyData,
                recentActivities
            });
        }

        // API Endpoint for Health Worker Stats
        [HttpGet]
        [Authorize(Roles = "HealthWorker")]
        public async Task<IActionResult> GetWorkerStats()
        {
            if (User.Identity == null || User.Identity.Name == null)
            {
                return Json(new { error = "User not authenticated" });
            }

            var userEmail = User.Identity.Name;
            var healthWorker = await _context.HealthWorkers
                .FirstOrDefaultAsync(h => h.Email == userEmail);

            if (healthWorker == null)
            {
                return Json(new { error = "Health worker not found" });
            }

            var today = DateTime.Today;

            var assignedPatients = await _context.Appointments
                .Where(a => a.HealthWorkerId == healthWorker.HealthWorkerId)
                .Select(a => a.PatientId)
                .Distinct()
                .CountAsync();

            var todayAppointmentsList = await _context.Appointments
                .Where(a => a.HealthWorkerId == healthWorker.HealthWorkerId &&
                           a.AppointmentDate == today &&
                           a.Status != AppointmentStatus.Cancelled)
                .Select(a => new
                {
                    a.AppointmentId,
                    AppointmentTime = a.AppointmentTime.ToString(@"hh\:mm"),
                    PatientName = a.Patient.FullName,
                    a.Reason,
                    Status = a.Status.ToString()
                })
                .ToListAsync();

            var totalConsultations = await _context.ConsultationRecords
                .CountAsync(c => c.HealthWorkerId == healthWorker.HealthWorkerId);

            var recentRecords = await _context.ConsultationRecords
                .Where(c => c.HealthWorkerId == healthWorker.HealthWorkerId)
                .OrderByDescending(c => c.ConsultationDate)
                .Take(10)
                .Select(c => new
                {
                    c.ConsultationId,
                    c.ConsultationDate,
                    PatientName = c.Patient.FullName,
                    c.Diagnosis,
                    c.FollowUpDate
                })
                .ToListAsync();

            var notifications = await _context.Notifications
                .Where(n => n.UserId == healthWorker.UserId)
                .OrderByDescending(n => n.CreatedAt)
                .Take(10)
                .Select(n => new { n.Message, n.IsRead, n.CreatedAt })
                .ToListAsync();

            return Json(new
            {
                assignedPatients,
                todayAppointments = todayAppointmentsList.Count,
                todayAppointmentsList = todayAppointmentsList,
                totalConsultations,
                recentRecords,
                notifications
            });
        }

        // API Endpoint for Patient Stats
        [HttpGet]
        [Authorize(Roles = "Patient")]
        public async Task<IActionResult> GetPatientStats()
        {
            if (User.Identity == null || User.Identity.Name == null)
            {
                return Json(new { error = "User not authenticated" });
            }

            var userEmail = User.Identity.Name;
            var patient = await _context.Patients
                .FirstOrDefaultAsync(p => p.Email == userEmail);

            if (patient == null)
            {
                return Json(new { error = "Patient not found" });
            }

            var today = DateTime.Today;

            var upcomingAppointments = await _context.Appointments
                .Where(a => a.PatientId == patient.PatientId &&
                           a.AppointmentDate >= today &&
                           a.Status != AppointmentStatus.Cancelled)
                .OrderBy(a => a.AppointmentDate)
                .ThenBy(a => a.AppointmentTime)
                .Take(10)
                .Select(a => new
                {
                    a.AppointmentId,
                    a.AppointmentDate,
                    AppointmentTime = a.AppointmentTime.ToString(@"hh\:mm"),
                    HealthWorkerName = a.HealthWorker.FullName,
                    a.Reason,
                    Status = a.Status.ToString(),
                    a.TelemedicineLink
                })
                .ToListAsync();

            var consultationHistory = await _context.ConsultationRecords
                .Where(c => c.PatientId == patient.PatientId)
                .OrderByDescending(c => c.ConsultationDate)
                .Take(10)
                .Select(c => new
                {
                    c.ConsultationId,
                    c.ConsultationDate,
                    HealthWorkerName = c.HealthWorker.FullName,
                    c.Diagnosis,
                    c.Prescription
                })
                .ToListAsync();

            var healthTips = await _context.HealthTips
                .Where(t => t.IsActive)
                .OrderByDescending(t => t.PublishedDate)
                .Take(5)
                .Select(t => new { t.Title, t.Content, t.PublishedDate })
                .ToListAsync();

            var totalConsultations = await _context.ConsultationRecords
                .CountAsync(c => c.PatientId == patient.PatientId);

            var completedAppointments = await _context.Appointments
                .CountAsync(a => a.PatientId == patient.PatientId && a.Status == AppointmentStatus.Completed);

            var pendingAppointments = await _context.Appointments
                .CountAsync(a => a.PatientId == patient.PatientId && a.Status == AppointmentStatus.Pending);

            var lastConsultation = await _context.ConsultationRecords
                .Where(c => c.PatientId == patient.PatientId)
                .OrderByDescending(c => c.ConsultationDate)
                .Select(c => c.ConsultationDate)
                .FirstOrDefaultAsync();

            return Json(new
            {
                upcomingAppointments,
                consultationHistory,
                healthTips,
                totalConsultations,
                completedAppointments,
                pendingAppointments,
                lastConsultation = lastConsultation != default ? lastConsultation.ToString("MMM dd, yyyy") : null
            });
        }
    }
}