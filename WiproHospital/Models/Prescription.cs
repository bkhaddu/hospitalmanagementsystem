namespace WiproHospital.Models;

public class Prescription
{
    public int Id { get; set; }
    public int AppointmentId { get; set; }
    public Appointment? Appointment { get; set; }
    public int MedicineId { get; set; }
    public Medicine? Medicine { get; set; }
    public string DoctorId { get; set; } = string.Empty;
    public ApplicationUser? DoctorUser { get; set; }
    public string Dosage { get; set; } = string.Empty;
    public string Duration { get; set; } = string.Empty;
    public string Instructions { get; set; } = string.Empty;
    public int? PatientAge { get; set; }
    public string? PatientGender { get; set; }
    public string? PatientWeight { get; set; }
    public string? Diagnosis { get; set; }
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
}
