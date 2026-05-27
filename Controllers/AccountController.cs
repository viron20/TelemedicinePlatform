using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TelemedicinePlatform.Data;
using TelemedicinePlatform.Models;
using TelemedicinePlatform.Models.ViewModels;

namespace TelemedicinePlatform.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AccountController> _logger;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            RoleManager<IdentityRole> roleManager,
            ApplicationDbContext context,
            ILogger<AccountController> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToAction("PatientDashboard", "Dashboard");
            }
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user != null && user.UserName != null)
                {
                    var result = await _signInManager.PasswordSignInAsync(user.UserName, model.Password, model.RememberMe, lockoutOnFailure: true);
                    if (result.Succeeded)
                    {
                        user.LastLoginAt = DateTime.UtcNow;
                        await _userManager.UpdateAsync(user);
                        _logger.LogInformation($"User {model.Email} logged in");

                        // Redirect based on role
                        if (await _userManager.IsInRoleAsync(user, "Admin"))
                            return RedirectToAction("AdminDashboard", "Dashboard");
                        if (await _userManager.IsInRoleAsync(user, "HealthWorker"))
                            return RedirectToAction("HealthWorkerDashboard", "Dashboard");

                        return RedirectToLocal(returnUrl);
                    }
                    if (result.IsLockedOut)
                    {
                        return View("Lockout");
                    }
                }
                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            }
            return View(model);
        }

        [HttpGet]
        public IActionResult Register(string role = "Patient")
        {
            ViewBag.Role = role;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new ApplicationUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    FullName = model.FullName,
                    Address = model.Address,
                    DateOfBirth = model.DateOfBirth,
                    Gender = model.Gender,
                    PhoneNumber = model.PhoneNumber,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true,
                    EmailConfirmed = true
                };

                var result = await _userManager.CreateAsync(user, model.Password);
                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, model.Role);

                    // Create role-specific record
                    if (model.Role == "Patient")
                    {
                        var patient = new Patient
                        {
                            UserId = user.Id,
                            FullName = model.FullName,
                            Gender = model.Gender ?? "Not specified",
                            BirthDate = model.DateOfBirth ?? DateTime.Now.AddYears(-20),
                            Address = model.Address ?? string.Empty,
                            ContactNumber = model.PhoneNumber ?? string.Empty,
                            Email = model.Email,
                            CreatedAt = DateTime.UtcNow
                        };
                        _context.Patients.Add(patient);
                    }
                    else if (model.Role == "HealthWorker")
                    {
                        var healthWorker = new HealthWorker
                        {
                            UserId = user.Id,
                            FullName = model.FullName,
                            Specialization = model.Specialization ?? "General Practice",
                            ContactNumber = model.PhoneNumber ?? string.Empty,
                            Email = model.Email,
                            AvailabilityStatus = true,
                            CreatedAt = DateTime.UtcNow
                        };
                        _context.HealthWorkers.Add(healthWorker);
                    }

                    await _context.SaveChangesAsync();
                    await _signInManager.SignInAsync(user, isPersistent: false);

                    TempData["Success"] = "Registration successful! Welcome to Telemedicine Platform.";
                    return RedirectToAction("PatientDashboard", "Dashboard");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        private IActionResult RedirectToLocal(string? returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return RedirectToAction("PatientDashboard", "Dashboard");
        }
    }
}