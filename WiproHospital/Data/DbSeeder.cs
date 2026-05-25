using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WiproHospital.Models;

namespace WiproHospital.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var db = services.GetRequiredService<ApplicationDbContext>();

        foreach (var role in new[] { Roles.Admin, Roles.Doctor, Roles.Patient })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        await EnsureUser(userManager, "admin@wiprohospital.com", "Wipro@123", "WIPRO Admin", Roles.Admin, "Administration");
        var doctorUser = await EnsureUser(userManager, "doctor@wiprohospital.com", "Wipro@123", "Dr. Olivia Martin", Roles.Doctor, "Cardiology");
        await EnsureUser(userManager, "patient@wiprohospital.com", "Wipro@123", "Eleanor Pena", Roles.Patient, "General", "Hypertension");

        if (!await db.Departments.AnyAsync())
        {
            db.Departments.AddRange(
                new Department { Name = "Cardiology", Description = "Heart and vascular care" },
                new Department { Name = "Neurology", Description = "Brain, spine and nerves" },
                new Department { Name = "Orthopedics", Description = "Bones and joints" },
                new Department { Name = "Pediatrics", Description = "Child healthcare" },
                new Department { Name = "Dermatology", Description = "Skin and hair care" },
                new Department { Name = "General Medicine", Description = "Primary and preventive care" });
        }

        if (!await db.Doctors.AnyAsync())
        {
            db.Doctors.Add(new Doctor
            {
                UserId = doctorUser.Id,
                Specialty = "Cardiologist",
                ConsultationFee = 1200,
                IsActive = true
            });
        }

        if (!await db.Medicines.AnyAsync())
        {
            var meds = new[]
            {
                new Medicine { Name = "Paracetamol", Category = "Analgesic", Form = "Tablet", Strength = "500 mg" },
                new Medicine { Name = "Ibuprofen", Category = "NSAID", Form = "Tablet", Strength = "400 mg" },
                new Medicine { Name = "Diclofenac", Category = "NSAID", Form = "Tablet", Strength = "50 mg" },
                new Medicine { Name = "Aspirin", Category = "Antiplatelet", Form = "Tablet", Strength = "75 mg" },
                new Medicine { Name = "Amoxicillin", Category = "Antibiotic", Form = "Capsule", Strength = "500 mg" },
                new Medicine { Name = "Azithromycin", Category = "Antibiotic", Form = "Tablet", Strength = "500 mg" },
                new Medicine { Name = "Cefixime", Category = "Antibiotic", Form = "Tablet", Strength = "200 mg" },
                new Medicine { Name = "Ciprofloxacin", Category = "Antibiotic", Form = "Tablet", Strength = "500 mg" },
                new Medicine { Name = "Metronidazole", Category = "Antimicrobial", Form = "Tablet", Strength = "400 mg" },
                new Medicine { Name = "Doxycycline", Category = "Antibiotic", Form = "Capsule", Strength = "100 mg" },
                new Medicine { Name = "Pantoprazole", Category = "Gastro", Form = "Tablet", Strength = "40 mg" },
                new Medicine { Name = "Omeprazole", Category = "Gastro", Form = "Capsule", Strength = "20 mg" },
                new Medicine { Name = "Famotidine", Category = "Gastro", Form = "Tablet", Strength = "20 mg" },
                new Medicine { Name = "Ondansetron", Category = "Antiemetic", Form = "Tablet", Strength = "4 mg" },
                new Medicine { Name = "ORS", Category = "Hydration", Form = "Sachet", Strength = "Standard" },
                new Medicine { Name = "Metformin", Category = "Diabetes", Form = "Tablet", Strength = "500 mg" },
                new Medicine { Name = "Glimepiride", Category = "Diabetes", Form = "Tablet", Strength = "2 mg" },
                new Medicine { Name = "Insulin Regular", Category = "Diabetes", Form = "Injection", Strength = "100 IU/ml" },
                new Medicine { Name = "Amlodipine", Category = "Hypertension", Form = "Tablet", Strength = "5 mg" },
                new Medicine { Name = "Telmisartan", Category = "Hypertension", Form = "Tablet", Strength = "40 mg" },
                new Medicine { Name = "Losartan", Category = "Hypertension", Form = "Tablet", Strength = "50 mg" },
                new Medicine { Name = "Atenolol", Category = "Hypertension", Form = "Tablet", Strength = "50 mg" },
                new Medicine { Name = "Atorvastatin", Category = "Lipid", Form = "Tablet", Strength = "10 mg" },
                new Medicine { Name = "Rosuvastatin", Category = "Lipid", Form = "Tablet", Strength = "10 mg" },
                new Medicine { Name = "Clopidogrel", Category = "Antiplatelet", Form = "Tablet", Strength = "75 mg" },
                new Medicine { Name = "Heparin", Category = "Anticoagulant", Form = "Injection", Strength = "5000 IU" },
                new Medicine { Name = "Warfarin", Category = "Anticoagulant", Form = "Tablet", Strength = "5 mg" },
                new Medicine { Name = "Levothyroxine", Category = "Endocrine", Form = "Tablet", Strength = "50 mcg" },
                new Medicine { Name = "Prednisolone", Category = "Steroid", Form = "Tablet", Strength = "10 mg" },
                new Medicine { Name = "Hydrocortisone", Category = "Steroid", Form = "Injection", Strength = "100 mg" },
                new Medicine { Name = "Salbutamol", Category = "Respiratory", Form = "Inhaler", Strength = "100 mcg" },
                new Medicine { Name = "Budesonide", Category = "Respiratory", Form = "Inhaler", Strength = "200 mcg" },
                new Medicine { Name = "Montelukast", Category = "Respiratory", Form = "Tablet", Strength = "10 mg" },
                new Medicine { Name = "Cetirizine", Category = "Allergy", Form = "Tablet", Strength = "10 mg" },
                new Medicine { Name = "Loratadine", Category = "Allergy", Form = "Tablet", Strength = "10 mg" },
                new Medicine { Name = "Chlorpheniramine", Category = "Allergy", Form = "Tablet", Strength = "4 mg" },
                new Medicine { Name = "Sertraline", Category = "Psychiatry", Form = "Tablet", Strength = "50 mg" },
                new Medicine { Name = "Escitalopram", Category = "Psychiatry", Form = "Tablet", Strength = "10 mg" },
                new Medicine { Name = "Alprazolam", Category = "Psychiatry", Form = "Tablet", Strength = "0.5 mg" },
                new Medicine { Name = "Diazepam", Category = "Psychiatry", Form = "Tablet", Strength = "5 mg" },
                new Medicine { Name = "Haloperidol", Category = "Psychiatry", Form = "Tablet", Strength = "5 mg" },
                new Medicine { Name = "Risperidone", Category = "Psychiatry", Form = "Tablet", Strength = "2 mg" },
                new Medicine { Name = "Phenytoin", Category = "Neurology", Form = "Tablet", Strength = "100 mg" },
                new Medicine { Name = "Levetiracetam", Category = "Neurology", Form = "Tablet", Strength = "500 mg" },
                new Medicine { Name = "Sodium Valproate", Category = "Neurology", Form = "Tablet", Strength = "500 mg" },
                new Medicine { Name = "Gabapentin", Category = "Neurology", Form = "Capsule", Strength = "300 mg" },
                new Medicine { Name = "Ferrous Sulfate", Category = "Hematology", Form = "Tablet", Strength = "60 mg" },
                new Medicine { Name = "Folic Acid", Category = "Hematology", Form = "Tablet", Strength = "5 mg" },
                new Medicine { Name = "Calcium Carbonate", Category = "Supplements", Form = "Tablet", Strength = "500 mg" },
                new Medicine { Name = "Vitamin D3", Category = "Supplements", Form = "Capsule", Strength = "60000 IU" },
                new Medicine { Name = "Multivitamin", Category = "Supplements", Form = "Tablet", Strength = "Standard" },
                new Medicine { Name = "Zinc Sulfate", Category = "Supplements", Form = "Tablet", Strength = "20 mg" },
                new Medicine { Name = "Albendazole", Category = "Antiparasitic", Form = "Tablet", Strength = "400 mg" },
                new Medicine { Name = "Ivermectin", Category = "Antiparasitic", Form = "Tablet", Strength = "12 mg" },
                new Medicine { Name = "Clotrimazole", Category = "Antifungal", Form = "Cream", Strength = "1%" },
                new Medicine { Name = "Fluconazole", Category = "Antifungal", Form = "Tablet", Strength = "150 mg" },
                new Medicine { Name = "Nystatin", Category = "Antifungal", Form = "Suspension", Strength = "100000 IU/ml" },
                new Medicine { Name = "Acyclovir", Category = "Antiviral", Form = "Tablet", Strength = "400 mg" },
                new Medicine { Name = "Oseltamivir", Category = "Antiviral", Form = "Capsule", Strength = "75 mg" },
                new Medicine { Name = "Lidocaine", Category = "Anesthetic", Form = "Injection", Strength = "2%" },
                new Medicine { Name = "Tramadol", Category = "Analgesic", Form = "Tablet", Strength = "50 mg" },
                new Medicine { Name = "Morphine", Category = "Analgesic", Form = "Injection", Strength = "10 mg/ml" },
                new Medicine { Name = "Dextrose", Category = "Emergency", Form = "Infusion", Strength = "25%" },
                new Medicine { Name = "Adrenaline", Category = "Emergency", Form = "Injection", Strength = "1 mg/ml" },
                new Medicine { Name = "Atropine", Category = "Emergency", Form = "Injection", Strength = "0.6 mg/ml" },
                new Medicine { Name = "Amiodarone", Category = "Cardiac", Form = "Injection", Strength = "150 mg" },
                new Medicine { Name = "Furosemide", Category = "Cardiac", Form = "Tablet", Strength = "40 mg" },
                new Medicine { Name = "Spironolactone", Category = "Cardiac", Form = "Tablet", Strength = "25 mg" }
            };

            db.Medicines.AddRange(meds);
        }

        await db.SaveChangesAsync();
    }

    private static async Task<ApplicationUser> EnsureUser(
        UserManager<ApplicationUser> userManager,
        string email,
        string password,
        string fullName,
        string role,
        string? department,
        string? conditions = null)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user == null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FullName = fullName,
                Department = department,
                ExistingConditions = conditions,
                EmailConfirmed = true
            };
            await userManager.CreateAsync(user, password);
        }

        if (!await userManager.IsInRoleAsync(user, role))
        {
            await userManager.AddToRoleAsync(user, role);
        }

        return user;
    }
}
