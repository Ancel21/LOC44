namespace CarRental.Application.DTOs.Bookings;

public class SearchCarsDto
{
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? Brand { get; set; }
    public string? Transmission { get; set; }
    public string? FuelType { get; set; }
    public int? MinSeats { get; set; }
    public decimal? MaxDailyRate { get; set; }
}
