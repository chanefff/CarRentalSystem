using CarRentalSystem.Models.DTOs;
using CarRentalSystem.Models.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CarRentalSystem.Host.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RentalsController : ControllerBase
{
    private readonly IRentalService _rentalService;

    public RentalsController(IRentalService rentalService)
    {
        _rentalService = rentalService;
    }

    [HttpPost("rent")]
    public async Task<ActionResult> RentCar(RentCarRequest request)
    {
        await _rentalService.RentCarAsync(request.CarId, request.CustomerId);
        return Ok();
    }

    [HttpPost("return/{carId}")]
    public async Task<ActionResult> ReturnCar(string carId)
    {
        await _rentalService.ReturnCarAsync(carId);
        return Ok();
    }
}
