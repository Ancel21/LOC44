using System.ComponentModel.DataAnnotations;

namespace CarRental.Application.DTOs.Bookings;

public class CreateBookingDto
{
    [Required]
    public Guid CarId { get; set; }

    [Required]
    public DateTime StartDate { get; set; }

    [Required]
    public DateTime EndDate { get; set; }

    public string? CustomerNotes { get; set; }
}
