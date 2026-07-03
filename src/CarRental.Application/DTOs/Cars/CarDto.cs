namespace CarRental.Application.DTOs.Cars;

public class CarDto
{
    public Guid Id { get; set; }
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }
    public string Color { get; set; } = string.Empty;
    public string LicensePlate { get; set; } = string.Empty;
    public int Seats { get; set; }
    public string Transmission { get; set; } = string.Empty;
    public string FuelType { get; set; } = string.Empty;
    public int Mileage { get; set; }
    public decimal DailyRate { get; set; }
    public decimal DepositAmount { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public List<string> Features { get; set; } = new();
    public string Status { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
}
