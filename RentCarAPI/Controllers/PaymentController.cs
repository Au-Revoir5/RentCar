using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentCar.Api.Data;
using RentCar.Api.DTOs;
using RentCar.Api.Models;

[ApiController]
[Route("api/payments")]
public class PaymentsController : ControllerBase
{
    private readonly RentCarDbContext _context;

    public PaymentsController(RentCarDbContext context)
    {
        _context = context;
    }

    // CONFIRM PAYMENT
    [HttpPost("confirm/{rentalId}")]
    public async Task<IActionResult> Confirm(Guid rentalId, PaymentConfirmDto dto)
    {
        var rental = await _context.TrRental.FindAsync(rentalId);
        if (rental == null)
            return NotFound();

        if (rental.PaymentStatus)
            return BadRequest("Already paid");

        rental.PaymentStatus = true;

        var payment = new TrPayment
        {
            PaymentId = Guid.NewGuid(),
            RentalId = rentalId,
            PaymentMethod = dto.PaymentMethod,
            PaymentDate = DateTime.UtcNow,
            Amount = rental.TotalPrice
        };

        _context.TrPayment.Add(payment);
        await _context.SaveChangesAsync();

        return Ok();
    }


    // Get payment preview by rentalId
    [HttpGet("item/{rentalId}")]
    public async Task<IActionResult> GetPaymentItem(Guid rentalId)
    {
        var item = await _context.TrRental
            .Include(r => r.Car)
                .ThenInclude(c => c.Images)
            .Where(r => r.RentalId == rentalId && !r.PaymentStatus)
            .Select(r => new CartItemDto
            {
                RentalId = r.RentalId,
                CarId = r.CarId,
                CarName = r.Car.Name + " " + r.Car.Model + " " + r.Car.Year,
                ImageUrl = r.Car.Images
                    .OrderBy(i => i.ImageCarId)
                    .Select(i => i.ImageLink)
                    .FirstOrDefault(),
                PickupDate = r.RentalDate,
                ReturnDate = r.ReturnDate,
                Days = EF.Functions.DateDiffDay(r.RentalDate, r.ReturnDate) + 1,
                PricePerDay = r.Car.PricePerDay,
                TotalPrice = r.TotalPrice
            })
            .FirstOrDefaultAsync();

        if (item == null)
            return NotFound();

        return Ok(item);
    }

}
