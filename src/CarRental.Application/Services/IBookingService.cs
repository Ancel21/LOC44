using CarRental.Application.DTOs.Bookings;

namespace CarRental.Application.Services;

public interface IBookingService
{
    Task<BookingDto> CreateBookingAsync(Guid userId, CreateBookingDto dto);
    Task<BookingDto?> GetBookingByIdAsync(Guid id);
    Task<IEnumerable<BookingDto>> GetUserBookingsAsync(Guid userId);
    Task<IEnumerable<BookingDto>> GetAllBookingsAsync();
    Task<IEnumerable<BookingDto>> GetPendingBookingsAsync();
    Task<BookingDto> ConfirmBookingAsync(Guid bookingId, string? adminNotes);
    Task<BookingDto> RejectBookingAsync(Guid bookingId, string rejectionReason);
    Task<BookingDto> MarkAsPaidAsync(Guid bookingId, string paymentReference);
    Task<BookingDto> CompleteBookingAsync(Guid bookingId, decimal? depositRefunded);
    Task<BookingDto> CancelBookingAsync(Guid bookingId);
}
