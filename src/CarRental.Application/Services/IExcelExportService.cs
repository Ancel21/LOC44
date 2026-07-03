namespace CarRental.Application.Services;

public interface IExcelExportService
{
    Task<byte[]> ExportMonthlyReportAsync(int year, int month);
}
