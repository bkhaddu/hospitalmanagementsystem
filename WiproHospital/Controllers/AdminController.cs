using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WiproHospital.Data;
using WiproHospital.Models;

namespace WiproHospital.Controllers;

[Authorize(Roles = Roles.Admin)]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;
    public AdminController(ApplicationDbContext db, UserManager<ApplicationUser> userManager) { _db = db; _userManager = userManager; }

    public async Task<IActionResult> Index()
    {
        ViewBag.TotalPatients = await _db.Users.CountAsync(u => true);
        ViewBag.TotalDoctors = await _db.Doctors.CountAsync();
        ViewBag.TotalAppointments = await _db.Appointments.CountAsync();
        ViewBag.TotalRevenue = await _db.Payments.Where(p => p.Status == "Paid").SumAsync(p => (decimal?)p.Amount) ?? 0;
        return View(await _db.Appointments.Include(a => a.Doctor).ThenInclude(d => d!.User).Include(a => a.Patient).OrderByDescending(a => a.AppointmentTime).Take(10).ToListAsync());
    }

    public async Task<IActionResult> Departments() => View(await _db.Departments.ToListAsync());
    [HttpPost] public async Task<IActionResult> AddDepartment(Department department) { if (!string.IsNullOrWhiteSpace(department.Name)) _db.Departments.Add(department); await _db.SaveChangesAsync(); return RedirectToAction(nameof(Departments)); }

    public async Task<IActionResult> Medicines() => View(await _db.Medicines.OrderBy(m => m.Name).ToListAsync());
    public async Task<IActionResult> Doctors() => View(await _db.Doctors.Include(d => d.User).ToListAsync());
    public async Task<IActionResult> Patients() => View(await _userManager.GetUsersInRoleAsync(Roles.Patient));
    [HttpPost]
    public async Task<IActionResult> AddDoctor(string fullName, string email, string specialty, decimal consultationFee, string password)
    {
        if (string.IsNullOrWhiteSpace(password))
        {
            TempData["DoctorError"] = "Password is required.";
            return RedirectToAction(nameof(Doctors));
        }

        var user = new ApplicationUser { FullName = fullName, UserName = email, Email = email, EmailConfirmed = true, Department = specialty };
        var result = await _userManager.CreateAsync(user, password);
        if (result.Succeeded)
        {
            await _userManager.AddToRoleAsync(user, Roles.Doctor);
            _db.Doctors.Add(new Doctor { UserId = user.Id, Specialty = specialty, ConsultationFee = consultationFee, IsActive = true });
            await _db.SaveChangesAsync();
        }
        else
        {
            TempData["DoctorError"] = string.Join(" ", result.Errors.Select(e => e.Description));
        }
        return RedirectToAction(nameof(Doctors));
    }
    [HttpPost] public async Task<IActionResult> DeleteDoctor(int id) { var d = await _db.Doctors.FindAsync(id); if (d != null) { _db.Doctors.Remove(d); await _db.SaveChangesAsync(); } return RedirectToAction(nameof(Doctors)); }
    [HttpPost] public async Task<IActionResult> UpdatePatient(string id, string fullName, string existingConditions) { var p = await _db.Users.FindAsync(id); if (p != null) { p.FullName = fullName; p.ExistingConditions = existingConditions; await _db.SaveChangesAsync(); } return RedirectToAction(nameof(Patients)); }
    [HttpPost] public async Task<IActionResult> DeletePatient(string id) { var p = await _db.Users.FindAsync(id); if (p != null) { _db.Users.Remove(p); await _db.SaveChangesAsync(); } return RedirectToAction(nameof(Patients)); }
    [HttpPost] public async Task<IActionResult> UpdateAppointmentPrice(int id, decimal price) { var a = await _db.Appointments.FindAsync(id); if (a != null) { a.Price = price; await _db.SaveChangesAsync(); } return RedirectToAction(nameof(Index)); }
    [HttpPost] public async Task<IActionResult> UpdateAppointmentTime(int id, DateTime appointmentTime) { var a = await _db.Appointments.FindAsync(id); if (a != null) { a.AppointmentTime = appointmentTime; await _db.SaveChangesAsync(); } return RedirectToAction(nameof(Index)); }
}
