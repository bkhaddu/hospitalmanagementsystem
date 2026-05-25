using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using WiproHospital.Models;

namespace WiproHospital.Services;

public static class PrescriptionPdfService
{
    public static byte[] Build(Prescription p)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(25);
                page.Size(PageSizes.A4);
                page.Content().Column(col =>
                {
                    col.Item().Background("#23B7B8").Padding(18).Column(header =>
                    {
                        header.Item().Text($"Dr. {p.DoctorUser?.FullName ?? "Doctor"}").FontSize(26).Bold().FontColor(Colors.White);
                        header.Item().Text(p.DoctorUser?.Department ?? "WIPRO Hospital").FontSize(13).FontColor(Colors.White);
                    });

                    col.Item().Background(Colors.White).Padding(20).Column(body =>
                    {
                        body.Item().Text($"Patient Name: {p.Appointment?.Patient?.FullName}").FontSize(14);
                        body.Item().Text($"Date: {p.CreatedOn:dd MMM yyyy}").FontSize(14);
                        body.Item().Text($"Age: {p.PatientAge?.ToString() ?? "-"}    Gender: {p.PatientGender ?? "-"}    Weight: {p.PatientWeight ?? "-"}").FontSize(14);
                        body.Item().Text($"Diagnosis: {p.Diagnosis ?? "-"}").FontSize(14);
                        body.Item().PaddingTop(12).Text("Rx").FontSize(36).Bold().FontColor("#1D4D6B");
                        body.Item().Text($"Medicine: {p.Medicine?.Name} ({p.Medicine?.Strength})").FontSize(14);
                        body.Item().Text($"Dosage: {p.Dosage}").FontSize(14);
                        body.Item().Text($"Duration: {p.Duration}").FontSize(14);
                        body.Item().Text($"Instructions: {p.Instructions}").FontSize(14);
                        body.Item().PaddingTop(26).AlignRight().Text("Signature").FontSize(14);
                    });
                });
            });
        }).GeneratePdf();
    }
}
