using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TelemedicinePlatform.Data;
using TelemedicinePlatform.Models;
using System.Diagnostics;

namespace TelemedicinePlatform.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var healthTips = await _context.HealthTips
                .Where(t => t.IsActive)
                .OrderByDescending(t => t.PublishedDate)
                .Take(3)
                .ToListAsync();

            var stats = new
            {
                TotalPatients = await _context.Patients.CountAsync(),
                TotalConsultations = await _context.ConsultationRecords.CountAsync(),
                ActiveHealthWorkers = await _context.HealthWorkers.CountAsync(h => h.AvailabilityStatus),
                SuccessRate = 95 // Example statistic
            };

            ViewBag.HealthTips = healthTips;
            ViewBag.Stats = stats;

            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult SDG3()
        {
            return View();
        }

        public IActionResult FAQ()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        public IActionResult PageNotFound()
        {
            return View();
        }
    }
}