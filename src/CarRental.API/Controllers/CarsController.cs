using CarRental.Application.DTOs.Bookings;
using CarRental.Application.DTOs.Cars;
using CarRental.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarRental.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CarsController : ControllerBase
{
    private readonly ICarService _carService;

    public CarsController(ICarService carService)
    {
        _carService = carService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllCars()
    {
        var cars = await _carService.GetAllCarsAsync();
        return Ok(cars);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetCarById(Guid id)
    {
        var car = await _carService.GetCarByIdAsync(id);
        if (car == null)
            return NotFound(new { message = "Voiture non trouvée" });

        return Ok(car);
    }

    [HttpPost("search")]
    public async Task<IActionResult> SearchAvailableCars([FromBody] SearchCarsDto searchDto)
    {
        var cars = await _carService.SearchAvailableCarsAsync(searchDto);
        return Ok(cars);
    }

    [HttpGet("{id}/availability")]
    public async Task<IActionResult> CheckAvailability(Guid id, [FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
    {
        var isAvailable = await _carService.IsCarAvailableAsync(id, startDate, endDate);
        return Ok(new { isAvailable });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> CreateCar([FromBody] CreateCarDto dto)
    {
        try
        {
            var car = await _carService.CreateCarAsync(dto);
            return CreatedAtAction(nameof(GetCarById), new { id = car.Id }, car);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCar(Guid id, [FromBody] CreateCarDto dto)
    {
        try
        {
            var car = await _carService.UpdateCarAsync(id, dto);
            return Ok(car);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCar(Guid id)
    {
        try
        {
            await _carService.DeleteCarAsync(id);
            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
