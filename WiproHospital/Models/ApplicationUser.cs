using Microsoft.AspNetCore.Identity;

namespace WiproHospital.Models;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public string? Department { get; set; }
    public string? ExistingConditions { get; set; }
    public string? ProfileImagePath { get; set; }
}
