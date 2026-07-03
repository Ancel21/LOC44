using CarRental.Application.DTOs.Cars;
using CarRental.Application.DTOs.Bookings;

namespace CarRental.Application.Services;

public interface ICarService
{
    Task<IEnumerable<CarDto>> GetAllCarsAsync();
    Task<CarDto?> GetCarByIdAsync(Guid id);
    Task<IEnumerable<CarDto>> SearchAvailableCarsAsync(SearchCarsDto searchDto);
    Task<CarDto> CreateCarAsync(CreateCarDto dto);
    Task<CarDto> UpdateCarAsync(Guid id, CreateCarDto dto);
    Task DeleteCarAsync(Guid id);
    Task<bool> IsCarAvailableAsync(Guid carId, DateTime startDate, DateTime endDate);
}
