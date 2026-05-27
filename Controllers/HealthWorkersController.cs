using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TelemedicinePlatform.Data;
using TelemedicinePlatform.Models;

namespace TelemedicinePlatform.Controllers
{
    [Authorize(Roles = "Admin")]
    public class HealthWorkersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<HealthWorkersController> _logger;

        public HealthWorkersController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, ILogger<HealthWorkersController> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        // GET: HealthWorkers
        public async Task<IActionResult> Index(string? searchString, int? pageNumber)
        {
            var healthWorkers = _context.HealthWorkers.Include(h => h.User).AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                healthWorkers = healthWorkers.Where(h => h.FullName.Contains(searchString)
                    || h.Specialization.Contains(searchString)
                    || h.Email.Contains(searchString));
                ViewBag.SearchString = searchString;
            }

            int pageSize = 10;
            var paginatedList = await PaginatedList<HealthWorker>.CreateAsync(healthWorkers.OrderBy(h => h.FullName), pageNumber ?? 1, pageSize);

            return View(paginatedList);
        }

        // GET: HealthWorkers/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var healthWorker = await _context.HealthWorkers
                .Include(h => h.User)
                .Include(h => h.Appointments)
                    .ThenInclude(a => a.Patient)
                .Include(h => h.Consultations)
                .FirstOrDefaultAsync(h => h.HealthWorkerId == id);

            if (healthWorker == null) return NotFound();

            return View(healthWorker);
        }

        // GET: HealthWorkers/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: HealthWorkers/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FullName,Specialization,ContactNumber,Email,LicenseNumber,YearsOfExperience")] HealthWorker healthWorker)
        {
            if (ModelState.IsValid)
            {
                // Check if user already exists
                var existingUser = await _userManager.FindByEmailAsync(healthWorker.Email);
                if (existingUser != null)
                {
                    ModelState.AddModelError("Email", "A user with this email already exists.");
                    return View(healthWorker);
                }

                // Create associated user account
                var user = new ApplicationUser
                {
                    UserName = healthWorker.Email,
                    Email = healthWorker.Email,
                    FullName = healthWorker.FullName,
                    PhoneNumber = healthWorker.ContactNumber,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true,
                    EmailConfirmed = true
                };

                var password = "Worker@123";
                var result = await _userManager.CreateAsync(user, password);

                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, "HealthWorker");

                    healthWorker.UserId = user.Id;
                    healthWorker.CreatedAt = DateTime.UtcNow;
                    healthWorker.AvailabilityStatus = true;

                    _context.Add(healthWorker);
                    await _context.SaveChangesAsync();

                    TempData["Success"] = "Health Worker created successfully! Default password: Worker@123";
                    return RedirectToAction(nameof(Index));
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            return View(healthWorker);
        }

        // GET: HealthWorkers/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var healthWorker = await _context.HealthWorkers.FindAsync(id);
            if (healthWorker == null) return NotFound();

            return View(healthWorker);
        }

        // POST: HealthWorkers/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("HealthWorkerId,FullName,Specialization,ContactNumber,Email,LicenseNumber,YearsOfExperience,AvailabilityStatus")] HealthWorker healthWorker)
        {
            if (id != healthWorker.HealthWorkerId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var existing = await _context.HealthWorkers.FindAsync(id);
                    if (existing == null) return NotFound();

                    existing.FullName = healthWorker.FullName;
                    existing.Specialization = healthWorker.Specialization;
                    existing.ContactNumber = healthWorker.ContactNumber;
                    existing.Email = healthWorker.Email;
                    existing.LicenseNumber = healthWorker.LicenseNumber;
                    existing.YearsOfExperience = healthWorker.YearsOfExperience;
                    existing.AvailabilityStatus = healthWorker.AvailabilityStatus;

                    _context.Update(existing);
                    await _context.SaveChangesAsync();

                    // Update associated user
                    var user = await _userManager.FindByIdAsync(existing.UserId);
                    if (user != null)
                    {
                        user.FullName = existing.FullName;
                        user.Email = existing.Email;
                        user.UserName = existing.Email;
                        user.PhoneNumber = existing.ContactNumber;
                        await _userManager.UpdateAsync(user);
                    }

                    TempData["Success"] = "Health Worker updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!HealthWorkerExists(healthWorker.HealthWorkerId)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(healthWorker);
        }

        // GET: HealthWorkers/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var healthWorker = await _context.HealthWorkers
                .Include(h => h.User)
                .FirstOrDefaultAsync(h => h.HealthWorkerId == id);
            if (healthWorker == null) return NotFound();

            return View(healthWorker);
        }

        // POST: HealthWorkers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var healthWorker = await _context.HealthWorkers.FindAsync(id);
            if (healthWorker != null)
            {
                // Delete associated user
                var user = await _userManager.FindByIdAsync(healthWorker.UserId);
                if (user != null)
                {
                    await _userManager.DeleteAsync(user);
                }
                _context.HealthWorkers.Remove(healthWorker);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Health Worker deleted successfully!";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool HealthWorkerExists(int id)
        {
            return _context.HealthWorkers.Any(e => e.HealthWorkerId == id);
        }
    }
}