using CarRental.Application.Services;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;

namespace CarRental.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;

    public EmailService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task SendEmailAsync(string to, string subject, string body)
    {
        var emailSettings = _configuration.GetSection("EmailSettings");
        var message = new MimeMessage();

        message.From.Add(new MailboxAddress(
            emailSettings["FromName"] ?? "Location de Voitures",
            emailSettings["FromEmail"] ?? "noreply@carlocation.com"
        ));

        message.To.Add(MailboxAddress.Parse(to));
        message.Subject = subject;

        var builder = new BodyBuilder { HtmlBody = body };
        message.Body = builder.ToMessageBody();

        using var client = new SmtpClient();
        try
        {
            await client.ConnectAsync(
                emailSettings["SmtpServer"] ?? "smtp.gmail.com",
                int.Parse(emailSettings["SmtpPort"] ?? "587"),
                SecureSocketOptions.StartTls
            );

            await client.AuthenticateAsync(
                emailSettings["Username"],
                emailSettings["Password"]
            );

            await client.SendAsync(message);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur envoi email: {ex.Message}");
        }
        finally
        {
            await client.DisconnectAsync(true);
        }
    }

    public async Task SendBookingConfirmationAsync(string userEmail, string userName, string carName, DateTime startDate, DateTime endDate)
    {
        var subject = "✅ Votre réservation a été confirmée !";
        var body = $@"
            <html>
            <body style='font-family: Arial, sans-serif;'>
                <h2 style='color: #4CAF50;'>Réservation Confirmée</h2>
                <p>Bonjour {userName},</p>
                <p>Bonne nouvelle ! Votre réservation a été confirmée.</p>
                <div style='background-color: #f5f5f5; padding: 15px; border-radius: 5px; margin: 20px 0;'>
                    <h3>Détails de la réservation:</h3>
                    <p><strong>Véhicule:</strong> {carName}</p>
                    <p><strong>Date de début:</strong> {startDate:dd/MM/yyyy}</p>
                    <p><strong>Date de fin:</strong> {endDate:dd/MM/yyyy}</p>
                </div>
                <p>Veuillez procéder au paiement pour finaliser votre réservation.</p>
                <p>À bientôt,<br/>L'équipe Location de Voitures</p>
            </body>
            </html>
        ";

        await SendEmailAsync(userEmail, subject, body);
    }

    public async Task SendBookingRejectionAsync(string userEmail, string userName, string carName, string reason)
    {
        var subject = "❌ Votre réservation n'a pas pu être confirmée";
        var body = $@"
            <html>
            <body style='font-family: Arial, sans-serif;'>
                <h2 style='color: #f44336;'>Réservation Non Confirmée</h2>
                <p>Bonjour {userName},</p>
                <p>Nous sommes désolés, mais votre réservation pour le véhicule <strong>{carName}</strong> n'a pas pu être confirmée.</p>
                <div style='background-color: #fff3cd; padding: 15px; border-radius: 5px; margin: 20px 0;'>
                    <p><strong>Raison:</strong> {reason}</p>
                </div>
                <p>N'hésitez pas à parcourir nos autres véhicules disponibles.</p>
                <p>Cordialement,<br/>L'équipe Location de Voitures</p>
            </body>
            </html>
        ";

        await SendEmailAsync(userEmail, subject, body);
    }

    public async Task SendMonthlyReportAsync(string adminEmail, byte[] excelFile, int year, int month)
    {
        var subject = $"📊 Rapport mensuel - {month:D2}/{year}";
        var body = $@"
            <html>
            <body style='font-family: Arial, sans-serif;'>
                <h2>Rapport Mensuel</h2>
                <p>Veuillez trouver ci-joint le rapport mensuel de {month:D2}/{year}.</p>
                <p>Ce rapport contient:</p>
                <ul>
                    <li>Liste complète des réservations</li>
                    <li>Historique des transactions</li>
                    <li>Statistiques du mois</li>
                </ul>
            </body>
            </html>
        ";

        var message = new MimeMessage();
        var emailSettings = _configuration.GetSection("EmailSettings");

        message.From.Add(new MailboxAddress(
            emailSettings["FromName"] ?? "Location de Voitures",
            emailSettings["FromEmail"] ?? "noreply@carlocation.com"
        ));

        message.To.Add(MailboxAddress.Parse(adminEmail));
        message.Subject = subject;

        var builder = new BodyBuilder { HtmlBody = body };
        builder.Attachments.Add($"Rapport_{month:D2}_{year}.xlsx", excelFile);
        message.Body = builder.ToMessageBody();

        using var client = new SmtpClient();
        try
        {
            await client.ConnectAsync(
                emailSettings["SmtpServer"] ?? "smtp.gmail.com",
                int.Parse(emailSettings["SmtpPort"] ?? "587"),
                SecureSocketOptions.StartTls
            );

            await client.AuthenticateAsync(
                emailSettings["Username"],
                emailSettings["Password"]
            );

            await client.SendAsync(message);
        }
        finally
        {
            await client.DisconnectAsync(true);
        }
    }
}
