using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentCar.Api.Data;
using RentCar.Api.DTOs;
using RentCar.Api.Models;

[ApiController]
[Route("api/rentals")]
public class RentController : ControllerBase
{
    private readonly RentCarDbContext _context;

    public RentController(RentCarDbContext context)
    {
        _context = context;
    }

    [HttpGet("preview")]
    public async Task<IActionResult> GetRentPreview(
        Guid carId,
        DateTime rentalDate,
        DateTime returnDate)
    {
        if (returnDate.Date < rentalDate.Date)
            return BadRequest("Invalid rental date");

        var car = await _context.MsCar
            .Include(c => c.Images)
            .FirstOrDefaultAsync(c => c.CarId == carId);

        if (car == null)
            return NotFound("Car not found");

        var days = (returnDate.Date - rentalDate.Date).Days + 1;
        var totalPrice = days * car.PricePerDay;

        return Ok(new
        {
            car.CarId,
            car.Name,
            car.Model,
            car.Year,
            car.Transmission,
            PassengerCount = car.NumberOfCarSeats,
            car.PricePerDay,
            RentalDate = rentalDate.Date,
            ReturnDate = returnDate.Date,
            TotalPrice = totalPrice,
            Images = car.Images
                .OrderBy(i => i.ImageCarId)
                .Select(i => i.ImageLink)
                .ToList()
        });
    }

    [HttpPost]
    public async Task<IActionResult> CreateRental(CreateRentalDto dto)
    {
        Console.WriteLine("CREATE RENTAL HIT");


        if (dto.CarId == Guid.Empty || dto.CustomerId == Guid.Empty)
            return BadRequest("Invalid CarId or CustomerId");

        if (dto.ReturnDate.Date < dto.RentalDate.Date)
            return BadRequest("Invalid rental date");

        var car = await _context.MsCar.FindAsync(dto.CarId);
        if (car == null)
            return NotFound("Car not found");

        var customerExists = await _context.MsCustomer
            .AnyAsync(c => c.CustomerId == dto.CustomerId);

        if (!customerExists)
            return NotFound("Customer not found");

        var days = (dto.ReturnDate.Date - dto.RentalDate.Date).Days + 1;
        var totalPrice = days * car.PricePerDay;

        var rental = new TrRental
        {
            RentalId = Guid.NewGuid(),
            RentalDate = dto.RentalDate.Date,
            ReturnDate = dto.ReturnDate.Date,
            TotalPrice = totalPrice,
            PaymentStatus = false,
            CustomerId = dto.CustomerId,
            CarId = dto.CarId
        };

        _context.TrRental.Add(rental);
        await _context.SaveChangesAsync();
        
        return Ok(new
        {
            rental.RentalId,
            rental.TotalPrice
        });
    }

    [HttpGet("cart-count/{customerId}")]
    public async Task<IActionResult> GetCartCount(Guid customerId)
    {
        var count = await _context.TrRental
            .CountAsync(r =>
                r.CustomerId == customerId &&
                r.PaymentStatus == false
            );

        return Ok(count);
    }

    // GET: api/rentals/history/{customerId}
    [HttpGet("history/{customerId}")]
    public async Task<IActionResult> GetRentalHistory(Guid customerId)
    {
        var history = await _context.TrRental
            .Include(r => r.Car)
            .Where(r => r.CustomerId == customerId)
            .OrderByDescending(r => r.RentalDate)
            .Select(r => new RentalHistoryDto
            {
                RentalId = r.RentalId,
                PickupDate = r.RentalDate,
                ReturnDate = r.ReturnDate,
                CarName = r.Car.Name + " " + r.Car.Model + " " + r.Car.Year,
                PricePerDay = r.Car.PricePerDay,
                Days = EF.Functions.DateDiffDay(r.RentalDate, r.ReturnDate) + 1,
                TotalPrice = r.TotalPrice,
                IsPaid = r.PaymentStatus
            })
            .ToListAsync();

        return Ok(history);
    }

}
