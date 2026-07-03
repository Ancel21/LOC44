using CarRental.Application.DTOs.Bookings;
using CarRental.Application.DTOs.Cars;
using CarRental.Core.Entities;
using CarRental.Core.Interfaces;

namespace CarRental.Application.Services;

public class CarService : ICarService
{
    private readonly IUnitOfWork _unitOfWork;

    public CarService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<CarDto>> GetAllCarsAsync()
    {
        var cars = await _unitOfWork.Cars.GetAllAsync();
        return cars.Select(MapToDto);
    }

    public async Task<CarDto?> GetCarByIdAsync(Guid id)
    {
        var car = await _unitOfWork.Cars.GetByIdAsync(id);
        return car == null ? null : MapToDto(car);
    }

    public async Task<IEnumerable<CarDto>> SearchAvailableCarsAsync(SearchCarsDto searchDto)
    {
        var cars = await _unitOfWork.Cars.FindAsync(c => c.Status == CarStatus.Available);
        var availableCars = new List<Car>();

        foreach (var car in cars)
        {
            if (searchDto.StartDate.HasValue && searchDto.EndDate.HasValue)
            {
                var isAvailable = await IsCarAvailableAsync(car.Id, searchDto.StartDate.Value, searchDto.EndDate.Value);
                if (!isAvailable) continue;
            }

            if (!string.IsNullOrEmpty(searchDto.Brand) && !car.Brand.Contains(searchDto.Brand, StringComparison.OrdinalIgnoreCase))
                continue;

            if (!string.IsNullOrEmpty(searchDto.Transmission) && car.Transmission.ToString() != searchDto.Transmission)
                continue;

            if (!string.IsNullOrEmpty(searchDto.FuelType) && car.FuelType.ToString() != searchDto.FuelType)
                continue;

            if (searchDto.MinSeats.HasValue && car.Seats < searchDto.MinSeats.Value)
                continue;

            if (searchDto.MaxDailyRate.HasValue && car.DailyRate > searchDto.MaxDailyRate.Value)
                continue;

            availableCars.Add(car);
        }

        return availableCars.Select(MapToDto);
    }

    public async Task<CarDto> CreateCarAsync(CreateCarDto dto)
    {
        var existingCar = (await _unitOfWork.Cars.FindAsync(c => c.LicensePlate == dto.LicensePlate)).FirstOrDefault();
        if (existingCar != null)
            throw new Exception("Une voiture avec cette plaque d'immatriculation existe déjà");

        var car = new Car
        {
            Brand = dto.Brand,
            Model = dto.Model,
            Year = dto.Year,
            Color = dto.Color,
            LicensePlate = dto.LicensePlate,
            VIN = dto.VIN,
            Seats = dto.Seats,
            Transmission = Enum.Parse<TransmissionType>(dto.Transmission),
            FuelType = Enum.Parse<FuelType>(dto.FuelType),
            Mileage = dto.Mileage,
            DailyRate = dto.DailyRate,
            DepositAmount = dto.DepositAmount,
            Description = dto.Description,
            ImageUrl = dto.ImageUrl,
            Features = dto.Features,
            Location = dto.Location,
            Status = CarStatus.Available
        };

        await _unitOfWork.Cars.AddAsync(car);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(car);
    }

    public async Task<CarDto> UpdateCarAsync(Guid id, CreateCarDto dto)
    {
        var car = await _unitOfWork.Cars.GetByIdAsync(id);
        if (car == null)
            throw new Exception("Voiture non trouvée");

        car.Brand = dto.Brand;
        car.Model = dto.Model;
        car.Year = dto.Year;
        car.Color = dto.Color;
        car.LicensePlate = dto.LicensePlate;
        car.VIN = dto.VIN;
        car.Seats = dto.Seats;
        car.Transmission = Enum.Parse<TransmissionType>(dto.Transmission);
        car.FuelType = Enum.Parse<FuelType>(dto.FuelType);
        car.Mileage = dto.Mileage;
        car.DailyRate = dto.DailyRate;
        car.DepositAmount = dto.DepositAmount;
        car.Description = dto.Description;
        car.ImageUrl = dto.ImageUrl;
        car.Features = dto.Features;
        car.Location = dto.Location;
        car.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.Cars.UpdateAsync(car);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(car);
    }

    public async Task DeleteCarAsync(Guid id)
    {
        var car = await _unitOfWork.Cars.GetByIdAsync(id);
        if (car == null)
            throw new Exception("Voiture non trouvée");

        await _unitOfWork.Cars.DeleteAsync(car);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<bool> IsCarAvailableAsync(Guid carId, DateTime startDate, DateTime endDate)
    {
        var overlappingBookings = await _unitOfWork.Bookings.FindAsync(b =>
            b.CarId == carId &&
            b.Status != BookingStatus.Cancelled &&
            b.Status != BookingStatus.Rejected &&
            ((b.StartDate <= startDate && b.EndDate >= startDate) ||
             (b.StartDate <= endDate && b.EndDate >= endDate) ||
             (b.StartDate >= startDate && b.EndDate <= endDate))
        );

        return !overlappingBookings.Any();
    }

    private static CarDto MapToDto(Car car)
    {
        return new CarDto
        {
            Id = car.Id,
            Brand = car.Brand,
            Model = car.Model,
            Year = car.Year,
            Color = car.Color,
            LicensePlate = car.LicensePlate,
            Seats = car.Seats,
            Transmission = car.Transmission.ToString(),
            FuelType = car.FuelType.ToString(),
            Mileage = car.Mileage,
            DailyRate = car.DailyRate,
            DepositAmount = car.DepositAmount,
            Description = car.Description,
            ImageUrl = car.ImageUrl,
            Features = car.Features,
            Status = car.Status.ToString(),
            Location = car.Location
        };
    }
}
