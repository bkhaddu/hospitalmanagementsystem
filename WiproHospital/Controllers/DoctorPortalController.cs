using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using WiproHospital.Data;
using WiproHospital.Models;
using WiproHospital.Services;

namespace WiproHospital.Controllers;

[Authorize(Roles = Roles.Doctor)]
public class DoctorPortalController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IWebHostEnvironment _env;

    public DoctorPortalController(ApplicationDbContext db, UserManager<ApplicationUser> userManager, IWebHostEnvironment env)
    {
        _db = db;
        _userManager = userManager;
        _env = env;
    }

    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        var doctor = await _db.Doctors.FirstOrDefaultAsync(d => d.UserId == user!.Id);
        if (doctor == null) return View((user!, new List<Appointment>(), new List<Medicine>()));

        var appointments = await _db.Appointments.Include(a => a.Patient).Where(a => a.DoctorId == doctor.Id).OrderByDescending(a => a.AppointmentTime).ToListAsync();
        var medicines = await _db.Medicines.OrderBy(m => m.Name).ToListAsync();
        ViewBag.Prescriptions = await _db.Prescriptions
            .Include(p => p.Medicine)
            .Include(p => p.Appointment)!.ThenInclude(a => a.Patient)
            .Where(p => p.DoctorId == user.Id)
            .OrderByDescending(p => p.CreatedOn)
            .ToListAsync();
        return View((user!, appointments, medicines));
    }

    [HttpPost]
    public async Task<IActionResult> UploadImage(IFormFile? image)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return RedirectToAction("DoctorLogin", "Account");

        if (image == null || image.Length == 0)
        {
            TempData["DoctorError"] = "Please choose an image file before uploading.";
            return RedirectToAction(nameof(Index));
        }

        var ext = Path.GetExtension(image.FileName).ToLowerInvariant();
        var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp" };
        if (!allowed.Contains(ext))
        {
            TempData["DoctorError"] = "Only JPG, JPEG, PNG, and WEBP images are allowed.";
            return RedirectToAction(nameof(Index));
        }

        if (image.Length > 5 * 1024 * 1024)
        {
            TempData["DoctorError"] = "Image size must be under 5 MB.";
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
            TempData["DoctorSuccess"] = "Profile image updated.";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> AddMedicine(string name, string category, string form, string strength)
    {
        if (!string.IsNullOrWhiteSpace(name))
        {
            _db.Medicines.Add(new Medicine
            {
                Name = name,
                Category = string.IsNullOrWhiteSpace(category) ? "General" : category,
                Form = string.IsNullOrWhiteSpace(form) ? "Tablet" : form,
                Strength = string.IsNullOrWhiteSpace(strength) ? "N/A" : strength
            });
            await _db.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Prescribe(int appointmentId, int medicineId, string? dosage, string? duration, string? instructions, int? patientAge, string? patientGender, string? patientWeight, string? diagnosis)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return RedirectToAction("DoctorLogin", "Account");

        if (string.IsNullOrWhiteSpace(dosage))
        {
            TempData["DoctorError"] = "Dosage is required to create a prescription.";
            return RedirectToAction(nameof(Index));
        }

        _db.Prescriptions.Add(new Prescription
        {
            AppointmentId = appointmentId,
            MedicineId = medicineId,
            DoctorId = user.Id,
            Dosage = dosage.Trim(),
            Duration = string.IsNullOrWhiteSpace(duration) ? "-" : duration.Trim(),
            Instructions = string.IsNullOrWhiteSpace(instructions) ? "-" : instructions.Trim(),
            PatientAge = patientAge,
            PatientGender = patientGender,
            PatientWeight = patientWeight,
            Diagnosis = diagnosis,
            CreatedOn = DateTime.UtcNow
        });
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> DownloadPrescription(int id)
    {
        var p = await _db.Prescriptions
            .Include(x => x.Medicine)
            .Include(x => x.DoctorUser)
            .Include(x => x.Appointment)!.ThenInclude(a => a.Patient)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (p?.Appointment == null) return NotFound();

        var docName = $"Prescription_{p.Appointment.Patient?.FullName?.Replace(" ", "_")}_{p.Id}.pdf";

        var bytes = PrescriptionPdfService.Build(p);

        return File(bytes, "application/pdf", docName);
    }
}
