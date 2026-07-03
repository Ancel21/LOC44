using CarRental.Application.DTOs.Bookings;
using CarRental.Core.Entities;
using CarRental.Core.Interfaces;

namespace CarRental.Application.Services;

public class BookingService : IBookingService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICarService _carService;

    public BookingService(IUnitOfWork unitOfWork, ICarService carService)
    {
        _unitOfWork = unitOfWork;
        _carService = carService;
    }

    public async Task<BookingDto> CreateBookingAsync(Guid userId, CreateBookingDto dto)
    {
        if (dto.StartDate < DateTime.UtcNow.Date)
            throw new Exception("La date de début ne peut pas être dans le passé");

        if (dto.EndDate <= dto.StartDate)
            throw new Exception("La date de fin doit être après la date de début");

        var car = await _unitOfWork.Cars.GetByIdAsync(dto.CarId);
        if (car == null)
            throw new Exception("Voiture non trouvée");

        if (car.Status != CarStatus.Available)
            throw new Exception("Cette voiture n'est pas disponible");

        var isAvailable = await _carService.IsCarAvailableAsync(dto.CarId, dto.StartDate, dto.EndDate);
        if (!isAvailable)
            throw new Exception("Cette voiture est déjà réservée pour ces dates");

        var totalDays = (dto.EndDate - dto.StartDate).Days;
        var totalAmount = car.DailyRate * totalDays;

        var booking = new Booking
        {
            UserId = userId,
            CarId = dto.CarId,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            TotalDays = totalDays,
            DailyRate = car.DailyRate,
            TotalAmount = totalAmount,
            DepositAmount = car.DepositAmount,
            CustomerNotes = dto.CustomerNotes,
            Status = BookingStatus.Pending
        };

        await _unitOfWork.Bookings.AddAsync(booking);
        await _unitOfWork.SaveChangesAsync();

        return await MapToDtoAsync(booking);
    }

    public async Task<BookingDto?> GetBookingByIdAsync(Guid id)
    {
        var booking = await _unitOfWork.Bookings.GetByIdAsync(id);
        return booking == null ? null : await MapToDtoAsync(booking);
    }

    public async Task<IEnumerable<BookingDto>> GetUserBookingsAsync(Guid userId)
    {
        var bookings = await _unitOfWork.Bookings.FindAsync(b => b.UserId == userId);
        var dtos = new List<BookingDto>();
        foreach (var booking in bookings.OrderByDescending(b => b.CreatedAt))
        {
            dtos.Add(await MapToDtoAsync(booking));
        }
        return dtos;
    }

    public async Task<IEnumerable<BookingDto>> GetAllBookingsAsync()
    {
        var bookings = await _unitOfWork.Bookings.GetAllAsync();
        var dtos = new List<BookingDto>();
        foreach (var booking in bookings.OrderByDescending(b => b.CreatedAt))
        {
            dtos.Add(await MapToDtoAsync(booking));
        }
        return dtos;
    }

    public async Task<IEnumerable<BookingDto>> GetPendingBookingsAsync()
    {
        var bookings = await _unitOfWork.Bookings.FindAsync(b => b.Status == BookingStatus.Pending);
        var dtos = new List<BookingDto>();
        foreach (var booking in bookings.OrderBy(b => b.CreatedAt))
        {
            dtos.Add(await MapToDtoAsync(booking));
        }
        return dtos;
    }

    public async Task<BookingDto> ConfirmBookingAsync(Guid bookingId, string? adminNotes)
    {
        var booking = await _unitOfWork.Bookings.GetByIdAsync(bookingId);
        if (booking == null)
            throw new Exception("Réservation non trouvée");

        if (booking.Status != BookingStatus.Pending)
            throw new Exception("Seules les réservations en attente peuvent être confirmées");

        booking.Status = BookingStatus.Confirmed;
        booking.ConfirmedAt = DateTime.UtcNow;
        booking.AdminNotes = adminNotes;
        booking.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.Bookings.UpdateAsync(booking);
        await _unitOfWork.SaveChangesAsync();

        return await MapToDtoAsync(booking);
    }

    public async Task<BookingDto> RejectBookingAsync(Guid bookingId, string rejectionReason)
    {
        var booking = await _unitOfWork.Bookings.GetByIdAsync(bookingId);
        if (booking == null)
            throw new Exception("Réservation non trouvée");

        if (booking.Status != BookingStatus.Pending)
            throw new Exception("Seules les réservations en attente peuvent être rejetées");

        booking.Status = BookingStatus.Rejected;
        booking.RejectionReason = rejectionReason;
        booking.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.Bookings.UpdateAsync(booking);
        await _unitOfWork.SaveChangesAsync();

        return await MapToDtoAsync(booking);
    }

    public async Task<BookingDto> MarkAsPaidAsync(Guid bookingId, string paymentReference)
    {
        var booking = await _unitOfWork.Bookings.GetByIdAsync(bookingId);
        if (booking == null)
            throw new Exception("Réservation non trouvée");

        if (booking.Status != BookingStatus.Confirmed)
            throw new Exception("La réservation doit être confirmée avant le paiement");

        booking.Status = BookingStatus.Paid;
        booking.PaymentStatus = PaymentStatus.Paid;
        booking.PaidAt = DateTime.UtcNow;
        booking.UpdatedAt = DateTime.UtcNow;

        var transaction = new Transaction
        {
            BookingId = bookingId,
            Type = TransactionType.Rental,
            Amount = booking.TotalAmount,
            Status = TransactionStatus.Completed,
            PaymentReference = paymentReference,
            Description = "Paiement de la location",
            ProcessedAt = DateTime.UtcNow
        };

        await _unitOfWork.Transactions.AddAsync(transaction);
        await _unitOfWork.Bookings.UpdateAsync(booking);
        await _unitOfWork.SaveChangesAsync();

        return await MapToDtoAsync(booking);
    }

    public async Task<BookingDto> CompleteBookingAsync(Guid bookingId, decimal? depositRefunded)
    {
        var booking = await _unitOfWork.Bookings.GetByIdAsync(bookingId);
        if (booking == null)
            throw new Exception("Réservation non trouvée");

        booking.Status = BookingStatus.Completed;
        booking.CompletedAt = DateTime.UtcNow;
        booking.DepositRefunded = depositRefunded;
        booking.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.Bookings.UpdateAsync(booking);
        await _unitOfWork.SaveChangesAsync();

        return await MapToDtoAsync(booking);
    }

    public async Task<BookingDto> CancelBookingAsync(Guid bookingId)
    {
        var booking = await _unitOfWork.Bookings.GetByIdAsync(bookingId);
        if (booking == null)
            throw new Exception("Réservation non trouvée");

        if (booking.Status == BookingStatus.Completed)
            throw new Exception("Une réservation terminée ne peut pas être annulée");

        booking.Status = BookingStatus.Cancelled;
        booking.CancelledAt = DateTime.UtcNow;
        booking.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.Bookings.UpdateAsync(booking);
        await _unitOfWork.SaveChangesAsync();

        return await MapToDtoAsync(booking);
    }

    private async Task<BookingDto> MapToDtoAsync(Booking booking)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(booking.UserId);
        var car = await _unitOfWork.Cars.GetByIdAsync(booking.CarId);

        return new BookingDto
        {
            Id = booking.Id,
            UserId = booking.UserId,
            UserName = $"{user?.FirstName} {user?.LastName}",
            UserEmail = user?.Email ?? "",
            UserPhone = user?.PhoneNumber ?? "",
            CarId = booking.CarId,
            CarBrand = car?.Brand ?? "",
            CarModel = car?.Model ?? "",
            CarLicensePlate = car?.LicensePlate ?? "",
            StartDate = booking.StartDate,
            EndDate = booking.EndDate,
            TotalDays = booking.TotalDays,
            DailyRate = booking.DailyRate,
            TotalAmount = booking.TotalAmount,
            DepositAmount = booking.DepositAmount,
            Status = booking.Status.ToString(),
            PaymentStatus = booking.PaymentStatus.ToString(),
            CustomerNotes = booking.CustomerNotes,
            AdminNotes = booking.AdminNotes,
            RejectionReason = booking.RejectionReason,
            CreatedAt = booking.CreatedAt,
            ConfirmedAt = booking.ConfirmedAt,
            PaidAt = booking.PaidAt
        };
    }
}
