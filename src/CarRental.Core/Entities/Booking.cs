namespace CarRental.Core.Entities;

public class Booking : BaseEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public Guid CarId { get; set; }
    public Car Car { get; set; } = null!;

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int TotalDays { get; set; }
    public decimal DailyRate { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal DepositAmount { get; set; }
    public decimal? DepositRefunded { get; set; }

    public BookingStatus Status { get; set; } = BookingStatus.Pending;
    public string? CustomerNotes { get; set; }
    public string? AdminNotes { get; set; }
    public string? RejectionReason { get; set; }

    public DateTime? ConfirmedAt { get; set; }
    public DateTime? PaidAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime? CancelledAt { get; set; }

    public string? PaymentIntentId { get; set; }
    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;

    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}

public enum BookingStatus
{
    Pending,
    Confirmed,
    Rejected,
    Paid,
    Active,
    Completed,
    Cancelled
}

public enum PaymentStatus
{
    Pending,
    Paid,
    Failed,
    Refunded,
    PartiallyRefunded
}
