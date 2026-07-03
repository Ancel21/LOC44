using CarRental.Application.DTOs.Bookings;
using CarRental.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CarRental.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BookingsController : ControllerBase
{
    private readonly IBookingService _bookingService;
    private readonly IEmailService _emailService;

    public BookingsController(IBookingService bookingService, IEmailService emailService)
    {
        _bookingService = bookingService;
        _emailService = emailService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateBooking([FromBody] CreateBookingDto dto)
    {
        try
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var booking = await _bookingService.CreateBookingAsync(userId, dto);
            return CreatedAtAction(nameof(GetBookingById), new { id = booking.Id }, booking);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetBookingById(Guid id)
    {
        var booking = await _bookingService.GetBookingByIdAsync(id);
        if (booking == null)
            return NotFound(new { message = "Réservation non trouvée" });

        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var userRole = User.FindFirstValue(ClaimTypes.Role);

        if (booking.UserId != userId && userRole != "Admin")
            return Forbid();

        return Ok(booking);
    }

    [HttpGet("my-bookings")]
    public async Task<IActionResult> GetMyBookings()
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var bookings = await _bookingService.GetUserBookingsAsync(userId);
        return Ok(bookings);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> GetAllBookings()
    {
        var bookings = await _bookingService.GetAllBookingsAsync();
        return Ok(bookings);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("pending")]
    public async Task<IActionResult> GetPendingBookings()
    {
        var bookings = await _bookingService.GetPendingBookingsAsync();
        return Ok(bookings);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("{id}/confirm")]
    public async Task<IActionResult> ConfirmBooking(Guid id, [FromBody] ConfirmBookingDto dto)
    {
        try
        {
            var booking = await _bookingService.ConfirmBookingAsync(id, dto.AdminNotes);

            await _emailService.SendBookingConfirmationAsync(
                booking.UserEmail,
                booking.UserName,
                $"{booking.CarBrand} {booking.CarModel}",
                booking.StartDate,
                booking.EndDate
            );

            return Ok(booking);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("{id}/reject")]
    public async Task<IActionResult> RejectBooking(Guid id, [FromBody] RejectBookingDto dto)
    {
        try
        {
            var booking = await _bookingService.RejectBookingAsync(id, dto.RejectionReason);

            await _emailService.SendBookingRejectionAsync(
                booking.UserEmail,
                booking.UserName,
                $"{booking.CarBrand} {booking.CarModel}",
                dto.RejectionReason
            );

            return Ok(booking);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("{id}/mark-paid")]
    public async Task<IActionResult> MarkAsPaid(Guid id, [FromBody] MarkAsPaidDto dto)
    {
        try
        {
            var booking = await _bookingService.MarkAsPaidAsync(id, dto.PaymentReference);
            return Ok(booking);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("{id}/complete")]
    public async Task<IActionResult> CompleteBooking(Guid id, [FromBody] CompleteBookingDto dto)
    {
        try
        {
            var booking = await _bookingService.CompleteBookingAsync(id, dto.DepositRefunded);
            return Ok(booking);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{id}/cancel")]
    public async Task<IActionResult> CancelBooking(Guid id)
    {
        try
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var userRole = User.FindFirstValue(ClaimTypes.Role);

            var booking = await _bookingService.GetBookingByIdAsync(id);
            if (booking == null)
                return NotFound(new { message = "Réservation non trouvée" });

            if (booking.UserId != userId && userRole != "Admin")
                return Forbid();

            booking = await _bookingService.CancelBookingAsync(id);
            return Ok(booking);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}

public record ConfirmBookingDto(string? AdminNotes);
public record RejectBookingDto(string RejectionReason);
public record MarkAsPaidDto(string PaymentReference);
public record CompleteBookingDto(decimal? DepositRefunded);
