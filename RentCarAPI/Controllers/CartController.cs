using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentCar.Api.Data;
using RentCar.Api.DTOs;

[ApiController]
[Route("api/cart")]
public class CartController : ControllerBase
{
    private readonly RentCarDbContext _context;

    public CartController(RentCarDbContext context)
    {
        _context = context;
    }

    // Get all unpaid rentals for a customer
    [HttpGet("{customerId}")]
    public async Task<IActionResult> GetCart(Guid customerId)
    {
        var items = await _context.TrRental
            .Include(r => r.Car)
                .ThenInclude(c => c.Images)
            .Where(r => r.CustomerId == customerId && !r.PaymentStatus)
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
            .ToListAsync();

        return Ok(items);
    }

    // Remove a rental from cart
    [HttpDelete("{customerId}/{rentalId}")]
    public async Task<IActionResult> RemoveFromCart(Guid customerId, Guid rentalId)
    {
        var rental = await _context.TrRental
            .FirstOrDefaultAsync(r =>
                r.RentalId == rentalId &&
                r.CustomerId == customerId
            );

        if (rental == null)
            return NotFound();

        if (rental.PaymentStatus)
            return BadRequest("Rental already paid");

        _context.TrRental.Remove(rental);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
