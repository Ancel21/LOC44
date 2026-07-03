using CarRental.Application.Services;
using CarRental.Core.Entities;
using CarRental.Core.Interfaces;
using OfficeOpenXml;

namespace CarRental.Infrastructure.Services;

public class ExcelExportService : IExcelExportService
{
    private readonly IUnitOfWork _unitOfWork;

    public ExcelExportService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
    }

    public async Task<byte[]> ExportMonthlyReportAsync(int year, int month)
    {
        var startDate = new DateTime(year, month, 1);
        var endDate = startDate.AddMonths(1).AddDays(-1);

        var bookings = await _unitOfWork.Bookings.FindAsync(b =>
            b.CreatedAt >= startDate && b.CreatedAt <= endDate);

        var transactions = await _unitOfWork.Transactions.FindAsync(t =>
            t.CreatedAt >= startDate && t.CreatedAt <= endDate);

        using var package = new ExcelPackage();

        await CreateBookingsSheetAsync(package, bookings);
        await CreateTransactionsSheetAsync(package, transactions);
        await CreateSummarySheetAsync(package, bookings, transactions);

        return await package.GetAsByteArrayAsync();
    }

    private async Task CreateBookingsSheetAsync(ExcelPackage package, IEnumerable<Booking> bookings)
    {
        var worksheet = package.Workbook.Worksheets.Add("Réservations");

        worksheet.Cells[1, 1].Value = "ID";
        worksheet.Cells[1, 2].Value = "Client";
        worksheet.Cells[1, 3].Value = "Email";
        worksheet.Cells[1, 4].Value = "Téléphone";
        worksheet.Cells[1, 5].Value = "Voiture";
        worksheet.Cells[1, 6].Value = "Immatriculation";
        worksheet.Cells[1, 7].Value = "Date début";
        worksheet.Cells[1, 8].Value = "Date fin";
        worksheet.Cells[1, 9].Value = "Jours";
        worksheet.Cells[1, 10].Value = "Prix/jour";
        worksheet.Cells[1, 11].Value = "Total";
        worksheet.Cells[1, 12].Value = "Caution";
        worksheet.Cells[1, 13].Value = "Statut";
        worksheet.Cells[1, 14].Value = "Paiement";
        worksheet.Cells[1, 15].Value = "Date création";

        var headerRange = worksheet.Cells[1, 1, 1, 15];
        headerRange.Style.Font.Bold = true;
        headerRange.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
        headerRange.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightBlue);

        int row = 2;
        foreach (var booking in bookings.OrderBy(b => b.CreatedAt))
        {
            var user = await _unitOfWork.Users.GetByIdAsync(booking.UserId);
            var car = await _unitOfWork.Cars.GetByIdAsync(booking.CarId);

            worksheet.Cells[row, 1].Value = booking.Id.ToString();
            worksheet.Cells[row, 2].Value = $"{user?.FirstName} {user?.LastName}";
            worksheet.Cells[row, 3].Value = user?.Email;
            worksheet.Cells[row, 4].Value = user?.PhoneNumber;
            worksheet.Cells[row, 5].Value = $"{car?.Brand} {car?.Model}";
            worksheet.Cells[row, 6].Value = car?.LicensePlate;
            worksheet.Cells[row, 7].Value = booking.StartDate.ToString("dd/MM/yyyy");
            worksheet.Cells[row, 8].Value = booking.EndDate.ToString("dd/MM/yyyy");
            worksheet.Cells[row, 9].Value = booking.TotalDays;
            worksheet.Cells[row, 10].Value = booking.DailyRate;
            worksheet.Cells[row, 11].Value = booking.TotalAmount;
            worksheet.Cells[row, 12].Value = booking.DepositAmount;
            worksheet.Cells[row, 13].Value = booking.Status.ToString();
            worksheet.Cells[row, 14].Value = booking.PaymentStatus.ToString();
            worksheet.Cells[row, 15].Value = booking.CreatedAt.ToString("dd/MM/yyyy HH:mm");

            row++;
        }

        worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
    }

    private async Task CreateTransactionsSheetAsync(ExcelPackage package, IEnumerable<Transaction> transactions)
    {
        var worksheet = package.Workbook.Worksheets.Add("Transactions");

        worksheet.Cells[1, 1].Value = "ID Transaction";
        worksheet.Cells[1, 2].Value = "ID Réservation";
        worksheet.Cells[1, 3].Value = "Type";
        worksheet.Cells[1, 4].Value = "Montant";
        worksheet.Cells[1, 5].Value = "Devise";
        worksheet.Cells[1, 6].Value = "Statut";
        worksheet.Cells[1, 7].Value = "Méthode paiement";
        worksheet.Cells[1, 8].Value = "Référence";
        worksheet.Cells[1, 9].Value = "Description";
        worksheet.Cells[1, 10].Value = "Date création";
        worksheet.Cells[1, 11].Value = "Date traitement";

        var headerRange = worksheet.Cells[1, 1, 1, 11];
        headerRange.Style.Font.Bold = true;
        headerRange.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
        headerRange.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGreen);

        int row = 2;
        foreach (var transaction in transactions.OrderBy(t => t.CreatedAt))
        {
            worksheet.Cells[row, 1].Value = transaction.Id.ToString();
            worksheet.Cells[row, 2].Value = transaction.BookingId.ToString();
            worksheet.Cells[row, 3].Value = transaction.Type.ToString();
            worksheet.Cells[row, 4].Value = transaction.Amount;
            worksheet.Cells[row, 5].Value = transaction.Currency;
            worksheet.Cells[row, 6].Value = transaction.Status.ToString();
            worksheet.Cells[row, 7].Value = transaction.PaymentMethod;
            worksheet.Cells[row, 8].Value = transaction.PaymentReference;
            worksheet.Cells[row, 9].Value = transaction.Description;
            worksheet.Cells[row, 10].Value = transaction.CreatedAt.ToString("dd/MM/yyyy HH:mm");
            worksheet.Cells[row, 11].Value = transaction.ProcessedAt?.ToString("dd/MM/yyyy HH:mm");

            row++;
        }

        worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
    }

    private Task CreateSummarySheetAsync(ExcelPackage package, IEnumerable<Booking> bookings, IEnumerable<Transaction> transactions)
    {
        var worksheet = package.Workbook.Worksheets.Add("Résumé");

        worksheet.Cells[1, 1].Value = "Statistiques du mois";
        worksheet.Cells[1, 1].Style.Font.Bold = true;
        worksheet.Cells[1, 1].Style.Font.Size = 14;

        worksheet.Cells[3, 1].Value = "Nombre total de réservations:";
        worksheet.Cells[3, 2].Value = bookings.Count();

        worksheet.Cells[4, 1].Value = "Réservations confirmées:";
        worksheet.Cells[4, 2].Value = bookings.Count(b => b.Status == BookingStatus.Confirmed || b.Status == BookingStatus.Paid);

        worksheet.Cells[5, 1].Value = "Réservations en attente:";
        worksheet.Cells[5, 2].Value = bookings.Count(b => b.Status == BookingStatus.Pending);

        worksheet.Cells[6, 1].Value = "Réservations rejetées:";
        worksheet.Cells[6, 2].Value = bookings.Count(b => b.Status == BookingStatus.Rejected);

        worksheet.Cells[7, 1].Value = "Réservations annulées:";
        worksheet.Cells[7, 2].Value = bookings.Count(b => b.Status == BookingStatus.Cancelled);

        worksheet.Cells[9, 1].Value = "Revenu total:";
        worksheet.Cells[9, 2].Value = transactions.Where(t => t.Type == TransactionType.Rental && t.Status == TransactionStatus.Completed).Sum(t => t.Amount);
        worksheet.Cells[9, 2].Style.Numberformat.Format = "#,##0.00 €";

        worksheet.Cells[10, 1].Value = "Cautions collectées:";
        worksheet.Cells[10, 2].Value = transactions.Where(t => t.Type == TransactionType.Deposit && t.Status == TransactionStatus.Completed).Sum(t => t.Amount);
        worksheet.Cells[10, 2].Style.Numberformat.Format = "#,##0.00 €";

        worksheet.Cells[11, 1].Value = "Cautions remboursées:";
        worksheet.Cells[11, 2].Value = transactions.Where(t => t.Type == TransactionType.DepositRefund && t.Status == TransactionStatus.Completed).Sum(t => t.Amount);
        worksheet.Cells[11, 2].Style.Numberformat.Format = "#,##0.00 €";

        var summaryRange = worksheet.Cells[3, 1, 11, 2];
        summaryRange.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
        summaryRange.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
        summaryRange.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
        summaryRange.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;

        worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

        return Task.CompletedTask;
    }
}
