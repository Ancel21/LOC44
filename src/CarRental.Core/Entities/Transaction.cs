namespace CarRental.Core.Entities;

public class Transaction : BaseEntity
{
    public Guid BookingId { get; set; }
    public Booking Booking { get; set; } = null!;

    public TransactionType Type { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "EUR";
    public TransactionStatus Status { get; set; } = TransactionStatus.Pending;

    public string? PaymentMethod { get; set; }
    public string? PaymentReference { get; set; }
    public string? Description { get; set; }

    public DateTime? ProcessedAt { get; set; }
}

public enum TransactionType
{
    Rental,
    Deposit,
    DepositRefund,
    Penalty,
    Refund
}

public enum TransactionStatus
{
    Pending,
    Completed,
    Failed,
    Cancelled
}
