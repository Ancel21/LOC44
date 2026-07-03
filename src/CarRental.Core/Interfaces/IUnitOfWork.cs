using CarRental.Core.Entities;

namespace CarRental.Core.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IRepository<User> Users { get; }
    IRepository<Car> Cars { get; }
    IRepository<Booking> Bookings { get; }
    IRepository<Transaction> Transactions { get; }

    Task<int> SaveChangesAsync();
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}
