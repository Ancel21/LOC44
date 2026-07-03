using CarRental.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarRental.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class ReportsController : ControllerBase
{
    private readonly IExcelExportService _excelService;
    private readonly IEmailService _emailService;
    private readonly IConfiguration _configuration;

    public ReportsController(
        IExcelExportService excelService,
        IEmailService emailService,
        IConfiguration configuration)
    {
        _excelService = excelService;
        _emailService = emailService;
        _configuration = configuration;
    }

    [HttpGet("monthly/{year}/{month}")]
    public async Task<IActionResult> GetMonthlyReport(int year, int month)
    {
        try
        {
            var excelFile = await _excelService.ExportMonthlyReportAsync(year, month);
            return File(excelFile, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", 
                $"Rapport_{month:D2}_{year}.xlsx");
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("monthly/{year}/{month}/send-email")]
    public async Task<IActionResult> SendMonthlyReportByEmail(int year, int month)
    {
        try
        {
            var excelFile = await _excelService.ExportMonthlyReportAsync(year, month);
            var adminEmail = _configuration["AdminEmail"] ?? "admin@carlocation.com";

            await _emailService.SendMonthlyReportAsync(adminEmail, excelFile, year, month);

            return Ok(new { message = "Rapport envoyé par email avec succès" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
