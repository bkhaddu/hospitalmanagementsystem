namespace WiproHospital.Models;

public class Appointment
{
    public int Id { get; set; }
    public string PatientId { get; set; } = string.Empty;
    public ApplicationUser? Patient { get; set; }
    public int DoctorId { get; set; }
    public Doctor? Doctor { get; set; }
    public DateTime AppointmentTime { get; set; }
    public string Status { get; set; } = "Booked";
    public decimal Price { get; set; }
    public string? Notes { get; set; }
}
