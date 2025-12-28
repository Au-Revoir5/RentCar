using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using RentCar.Api.Data;
using RentCar.Api.DTOs;
using RentCar.Api.Models;

namespace RentCar.Api.Controllers;

[ApiController]
[Route("api/account")]
public class AccountController : ControllerBase
{
    private readonly RentCarDbContext _context;
    private readonly PasswordHasher<MsCustomer> _passwordHasher;

    public AccountController(RentCarDbContext context)
    {
        _context = context;
        _passwordHasher = new PasswordHasher<MsCustomer>();
    }

    //  REGISTER 

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState.Values.First().Errors.First().ErrorMessage);

        var emailExists = await _context.MsCustomer
            .AnyAsync(c => c.Email == request.Email);

        if (emailExists)
            return BadRequest("Email sudah terdaftar");

        var phoneExists = await _context.MsCustomer
            .AnyAsync(c => c.PhoneNumber == request.PhoneNumber);

        if (phoneExists)
            return BadRequest("Nomor telefon sudah terdaftar");

        var customer = new MsCustomer
        {
            CustomerId = Guid.NewGuid(),
            Name = request.Name,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber,
            Address = request.Address,
            DriverLicenseNumber = request.DriverLicenseNumber
        };

        customer.Password =
            _passwordHasher.HashPassword(customer, request.Password);

        _context.MsCustomer.Add(customer);
        await _context.SaveChangesAsync();

        return Ok("Registrasi berhasil");
    }

    //  LOGIN 

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var customer = await _context.MsCustomer
            .FirstOrDefaultAsync(c => c.Email == request.Email);

        if (customer == null)
            return Unauthorized("Username atau password salah");

        var result = _passwordHasher.VerifyHashedPassword(
            customer,
            customer.Password,
            request.Password
        );

        if (result == PasswordVerificationResult.Failed)
            return Unauthorized("Username atau password salah");

        return Ok(new
        {
            name = customer.Name,
            customerId = customer.CustomerId
        });
    }
}
