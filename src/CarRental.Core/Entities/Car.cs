namespace CarRental.Core.Entities;

public class Car : BaseEntity
{
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }
    public string Color { get; set; } = string.Empty;
    public string LicensePlate { get; set; } = string.Empty;
    public string VIN { get; set; } = string.Empty;
    public int Seats { get; set; }
    public TransmissionType Transmission { get; set; }
    public FuelType FuelType { get; set; }
    public int Mileage { get; set; }
    public decimal DailyRate { get; set; }
    public decimal DepositAmount { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public List<string> Features { get; set; } = new();
    public CarStatus Status { get; set; } = CarStatus.Available;
    public string Location { get; set; } = string.Empty;

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}

public enum TransmissionType
{
    Manual,
    Automatic
}

public enum FuelType
{
    Gasoline,
    Diesel,
    Electric,
    Hybrid
}

public enum CarStatus
{
    Available,
    Rented,
    Maintenance,
    Unavailable
}
