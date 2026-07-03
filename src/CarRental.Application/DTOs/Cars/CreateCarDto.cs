using System.ComponentModel.DataAnnotations;

namespace CarRental.Application.DTOs.Cars;

public class CreateCarDto
{
    [Required]
    public string Brand { get; set; } = string.Empty;

    [Required]
    public string Model { get; set; } = string.Empty;

    [Range(1900, 2100)]
    public int Year { get; set; }

    [Required]
    public string Color { get; set; } = string.Empty;

    [Required]
    public string LicensePlate { get; set; } = string.Empty;

    [Required]
    public string VIN { get; set; } = string.Empty;

    [Range(2, 9)]
    public int Seats { get; set; }

    [Required]
    public string Transmission { get; set; } = string.Empty;

    [Required]
    public string FuelType { get; set; } = string.Empty;

    [Range(0, 999999)]
    public int Mileage { get; set; }

    [Range(0.01, 9999.99)]
    public decimal DailyRate { get; set; }

    [Range(0, 9999.99)]
    public decimal DepositAmount { get; set; }

    public string Description { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public List<string> Features { get; set; } = new();
    public string Location { get; set; } = string.Empty;
}
