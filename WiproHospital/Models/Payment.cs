namespace WiproHospital.Models;

public class Payment
{
    public int Id { get; set; }
    public int AppointmentId { get; set; }
    public Appointment? Appointment { get; set; }
    public decimal Amount { get; set; }
    public string Method { get; set; } = "Card";
    public string Status { get; set; } = "Pending";
    public DateTime PaidOn { get; set; } = DateTime.UtcNow;
}
