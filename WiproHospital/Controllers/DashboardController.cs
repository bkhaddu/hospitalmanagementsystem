using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WiproHospital.Data;
using WiproHospital.Models;

namespace WiproHospital.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public DashboardController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return RedirectToPage("/Account/Login", new { area = "Identity" });

        if (await _userManager.IsInRoleAsync(user, Roles.Admin)) return RedirectToAction("Index", "Admin");
        if (await _userManager.IsInRoleAsync(user, Roles.Doctor)) return RedirectToAction("Index", "DoctorPortal");
        return RedirectToAction("Index", "PatientPortal");
    }

    [AllowAnonymous]
    public async Task<IActionResult> Landing()
    {
        ViewBag.Departments = await _db.Departments.AsNoTracking().ToListAsync();
        return View();
    }

    [AllowAnonymous]
    public async Task<IActionResult> DepartmentDoctors(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return RedirectToAction(nameof(Landing));

        var doctors = await _db.Doctors
            .Include(d => d.User)
            .Where(d => d.IsActive && (d.User!.Department == name || d.Specialty.Contains(name)))
            .OrderBy(d => d.User!.FullName)
            .ToListAsync();

        ViewBag.DepartmentName = name;
        return View(doctors);
    }
}
