using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WiproHospital.Data;
using WiproHospital.Models;
using WiproHospital.Services;

namespace WiproHospital.Controllers;

[Authorize(Roles = Roles.Patient)]
public class PatientPortalController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IWebHostEnvironment _env;

    public PatientPortalController(ApplicationDbContext db, UserManager<ApplicationUser> userManager, IWebHostEnvironment env)
    {
        _db = db;
        _userManager = userManager;
        _env = env;
    }

    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        var appointments = await _db.Appointments.Include(a => a.Doctor).ThenInclude(d => d!.User)
            .Where(a => a.PatientId == user!.Id).OrderByDescending(a => a.AppointmentTime).ToListAsync();
        ViewBag.Departments = await _db.Departments.ToListAsync();
        ViewBag.Doctors = await _db.Doctors.Include(d => d.User).Where(d => d.IsActive).ToListAsync();
        ViewBag.Prescriptions = await _db.Prescriptions
            .Include(p => p.Medicine)
            .Include(p => p.DoctorUser)
            .Include(p => p.Appointment)
            .Where(p => p.Appointment!.PatientId == user.Id)
            .OrderByDescending(p => p.CreatedOn)
            .ToListAsync();
        return View((user!, appointments));
    }

    [HttpPost]
    public async Task<IActionResult> UploadImage(IFormFile? image)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return RedirectToAction("PatientLogin", "Account");

        if (image == null || image.Length == 0)
        {
            TempData["PatientError"] = "Please choose an image file before uploading.";
            return RedirectToAction(nameof(Index));
        }

        var ext = Path.GetExtension(image.FileName).ToLowerInvariant();
        var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp" };
        if (!allowed.Contains(ext))
        {
            TempData["PatientError"] = "Only JPG, JPEG, PNG, and WEBP images are allowed.";
            return RedirectToAction(nameof(Index));
        }

        if (image.Length > 5 * 1024 * 1024)
        {
            TempData["PatientError"] = "Image size must be under 5 MB.";
            return RedirectToAction(nameof(Index));
        }

        if (user != null && image != null && image.Length > 0)
        {
            var webRoot = _env.WebRootPath;
            if (string.IsNullOrWhiteSpace(webRoot))
            {
                webRoot = Path.Combine(_env.ContentRootPath, "wwwroot");
            }
            Directory.CreateDirectory(webRoot);
            var uploadDir = Path.Combine(webRoot, "uploads", "profiles");
            Directory.CreateDirectory(uploadDir);
            var fileName = $"{user.Id}_{Guid.NewGuid():N}{Path.GetExtension(image.FileName)}";
            var fullPath = Path.Combine(uploadDir, fileName);
            await using var stream = System.IO.File.Create(fullPath);
            await image.CopyToAsync(stream);
            user.ProfileImagePath = $"/uploads/profiles/{fileName}";
            await _userManager.UpdateAsync(user);
            TempData["PatientSuccess"] = "Profile image updated.";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> UpdateConditions(string existingConditions)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user != null)
        {
            user.ExistingConditions = existingConditions;
            await _userManager.UpdateAsync(user);
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Book(int doctorId, DateTime appointmentTime, string? notes)
    {
        var user = await _userManager.GetUserAsync(User);
        var doctor = await _db.Doctors.FindAsync(doctorId);
        if (user != null && doctor != null)
        {
            _db.Appointments.Add(new Appointment
            {
                DoctorId = doctorId,
                PatientId = user.Id,
                AppointmentTime = appointmentTime,
                Notes = notes,
                Price = doctor.ConsultationFee,
                Status = "Booked"
            });
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Payment(int id)
    {
        var appointment = await _db.Appointments.Include(a => a.Doctor).ThenInclude(d => d!.User).FirstAsync(a => a.Id == id);
        return View(appointment);
    }

    [HttpPost]
    public async Task<IActionResult> Pay(int appointmentId, string method)
    {
        var appt = await _db.Appointments.FindAsync(appointmentId);
        if (appt != null)
        {
            _db.Payments.Add(new Payment { AppointmentId = appointmentId, Amount = appt.Price, Method = method, Status = "Paid" });
            appt.Status = "Paid";
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> DownloadPrescription(int id)
    {
        var p = await _db.Prescriptions
            .Include(x => x.Medicine)
            .Include(x => x.DoctorUser)
            .Include(x => x.Appointment)!.ThenInclude(a => a.Patient)
            .FirstOrDefaultAsync(x => x.Id == id);
        var user = await _userManager.GetUserAsync(User);
        if (p?.Appointment == null || user == null || p.Appointment.PatientId != user.Id) return NotFound();

        var docName = $"Prescription_{p.Appointment.Patient?.FullName?.Replace(" ", "_")}_{p.Id}.pdf";
        var bytes = PrescriptionPdfService.Build(p);
        return File(bytes, "application/pdf", docName);
    }
}
