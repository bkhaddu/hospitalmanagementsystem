WiproHospital - Hospital Management System
A role-based Hospital Management System built with ASP.NET Core MVC, Entity Framework Core, and ASP.NET Identity.

Features
Role-based access for:
Admin
Doctor
Patient
Patient registration and login
Doctor/admin/patient dedicated portals
Department and doctor management
Appointment booking and status tracking
Payment flow for booked appointments
Prescription creation and PDF download (QuestPDF)
Profile image upload for doctors and patients
Seeded sample data for quick local testing
Tech Stack
.NET 8 (net8.0)
ASP.NET Core MVC
Entity Framework Core 8
ASP.NET Core Identity (with roles)
SQL Server
QuestPDF
Bootstrap + jQuery
Project Structure
WiproHospital/Controllers - MVC controllers
WiproHospital/Models - Domain and view models
WiproHospital/Data - ApplicationDbContext and seeding
WiproHospital/Migrations - EF Core migrations
WiproHospital/Views - Razor views
WiproHospital/wwwroot - static assets
Prerequisites
.NET SDK 8.0+
SQL Server (LocalDB or SQL Server instance)
Visual Studio 2022 / VS Code (optional)
Setup and Run
Clone the repository.
Go to the project folder:
cd WiproHospital
Update connection string in appsettings.json if needed:
"DefaultConnection": "Server=localhost;Database=HospitalDB_WIPRO;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
Restore packages and run:
dotnet restore
dotnet run
Database
Migrations are applied automatically at startup (db.Database.Migrate()).
Seed data runs automatically at startup (DbSeeder.SeedAsync(...)).
Default roles are created: Admin, Doctor, Patient.
Default Seed Credentials
Admin: admin@wiprohospital.com / Wipro@123
Doctor: doctor@wiprohospital.com / Wipro@123
Patient: patient@wiprohospital.com / Wipro@123
Main Workflows
Patient:
Register/login
Book appointments
Pay consultation fees
Download prescriptions
Doctor:
View appointments
Add medicines
Create prescriptions
Download prescription PDFs
Admin:
Manage doctors, departments, patients
View appointment and revenue dashboard
Update appointment pricing/timing
Notes
Default route is: Dashboard/Landing
HTTPS redirection is disabled in Development and enabled outside Development.
Uploaded profile images are stored under wwwroot/uploads/profiles.
License
This project is for educational/internal use. Add your preferred license before public distribution.
