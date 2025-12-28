using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentCar.Api.Data;
using RentCar.Api.DTOs;

[ApiController]
[Route("api/cars")]
public class CarsController : ControllerBase
{
    private readonly RentCarDbContext _context;

    public CarsController(RentCarDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetCars(
        int? year,
        DateTime? pickupDate,
        DateTime? returnDate,
        int page = 1,
        int pageSize = 6,
        string sort = "price_asc")
    {
        var query = _context.MsCar
            .Include(c => c.Images)
            .AsQueryable();

        if (year.HasValue)
            query = query.Where(c => c.Year == year);

        // Normalize dates once
        DateTime? pickup = pickupDate?.Date;
        DateTime? ret = returnDate?.Date;

        query = sort switch
        {
            "price_desc" => query.OrderByDescending(c => c.PricePerDay),
            "year_asc" => query.OrderBy(c => c.Year),
            "year_desc" => query.OrderByDescending(c => c.Year),
            _ => query.OrderBy(c => c.PricePerDay)
        };

        var totalCount = await query.CountAsync();

        var cars = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new CarResponseDto
            {
                CarId = c.CarId,
                Name = $"{c.Name} {c.Model}",
                Year = c.Year,
                PricePerDay = c.PricePerDay,
                ImageUrl = c.Images
                    .OrderBy(i => i.ImageCarId)
                    .Select(i => i.ImageLink)
                    .FirstOrDefault() ?? "",

                IsAvailable = !(pickup.HasValue && ret.HasValue &&
                    _context.TrRental.Any(r =>
                        r.CarId == c.CarId &&
                        r.RentalDate <= ret &&
                        r.ReturnDate >= pickup
                    ))
            })
            .ToListAsync();

        return Ok(new
        {
            totalCount,
            page,
            pageSize,
            totalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
            data = cars
        });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetCarById(Guid id)
    {
        var car = await _context.MsCar
            .Include(c => c.Images)
            .FirstOrDefaultAsync(c => c.CarId == id);

        if (car == null)
            return NotFound();

        return Ok(new
        {
            car.CarId,
            Name = $"{car.Name} {car.Model}",
            Type = car.Model,
            Transmission = car.Transmission,
            PassengerCount = car.NumberOfCarSeats,
            PricePerDay = car.PricePerDay,
            ImageUrls = car.Images.Select(i => i.ImageLink).ToList()
        });
    }

    [HttpGet("years")]
    public async Task<IActionResult> GetAvailableYears()
    {
        var years = await _context.MsCar
            .Select(c => c.Year)
            .Distinct()
            .OrderByDescending(y => y)
            .ToListAsync();

        return Ok(years);
    }
}
