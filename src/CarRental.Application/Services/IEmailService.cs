namespace CarRental.Application.Services;

public interface IEmailService
{
    Task SendEmailAsync(string to, string subject, string body);
    Task SendBookingConfirmationAsync(string userEmail, string userName, string carName, DateTime startDate, DateTime endDate);
    Task SendBookingRejectionAsync(string userEmail, string userName, string carName, string reason);
    Task SendMonthlyReportAsync(string adminEmail, byte[] excelFile, int year, int month);
}
