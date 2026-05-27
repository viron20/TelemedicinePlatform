using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TelemedicinePlatform.Data;

namespace TelemedicinePlatform.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ReportsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var today = DateTime.Today;
            var startOfMonth = new DateTime(today.Year, today.Month, 1);
            var startOfYear = new DateTime(today.Year, 1, 1);

            var stats = new
            {
                TotalPatients = await _context.Patients.CountAsync(),
                TotalAppointments = await _context.Appointments.CountAsync(),
                TotalConsultations = await _context.ConsultationRecords.CountAsync(),
                MonthlyAppointments = await _context.Appointments.CountAsync(a => a.AppointmentDate >= startOfMonth),
                MonthlyConsultations = await _context.ConsultationRecords.CountAsync(c => c.ConsultationDate >= startOfMonth),
                YearlyAppointments = await _context.Appointments.CountAsync(a => a.AppointmentDate >= startOfYear),
                YearlyConsultations = await _context.ConsultationRecords.CountAsync(c => c.ConsultationDate >= startOfYear),
                CompletionRate = await GetCompletionRate(),
                PopularDiagnoses = await _context.ConsultationRecords
                    .GroupBy(c => c.Diagnosis)
                    .Select(g => new { Diagnosis = g.Key, Count = g.Count() })
                    .OrderByDescending(g => g.Count)
                    .Take(5)
                    .ToListAsync()
            };

            ViewBag.Stats = stats;
            return View();
        }

        private async Task<double> GetCompletionRate()
        {
            var total = await _context.Appointments.CountAsync();
            if (total == 0) return 0;

            var completed = await _context.Appointments.CountAsync(a => a.Status == Models.AppointmentStatus.Completed);
            return Math.Round((double)completed / total * 100, 2);
        }
    }
}