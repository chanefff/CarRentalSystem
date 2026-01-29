using CarRentalSystem.Models.DTOs;
using CarRentalSystem.Models.Interfaces;
using CarRentalSystem.Models.Models;
using MapsterMapper;
using Microsoft.AspNetCore.Mvc;

namespace CarRentalSystem.Host.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CarsController : ControllerBase
{
    private readonly ICarService _carService;
    private readonly IMapper _mapper;

    public CarsController(ICarService carService, IMapper mapper)
    {
        _carService = carService;
        _mapper = mapper;
    }

    
    [HttpGet]
    public async Task<ActionResult<List<CarResponse>>> GetAll()
    {
        var cars = await _carService.GetAllAsync();
        var response = _mapper.Map<List<CarResponse>>(cars);
        return Ok(response);
    }

    
    [HttpGet("{id}")]
    public async Task<ActionResult<CarResponse>> GetById(string id)
    {
        var car = await _carService.GetByIdAsync(id);
        if (car == null)
            return NotFound();

        return Ok(_mapper.Map<CarResponse>(car));
    }

    
    [HttpPost]
    public async Task<ActionResult> Add(AddCarRequest request)
    {
        var car = _mapper.Map<Car>(request);
        await _carService.AddAsync(car);

        return CreatedAtAction(nameof(GetById), new { id = car.Id }, null);
    }

    
    [HttpPut("{id}")]
    public async Task<ActionResult> Update(string id, AddCarRequest request)
    {
        var car = await _carService.GetByIdAsync(id);
        if (car == null)
            return NotFound();

        car.Brand = request.Brand;
        car.Model = request.Model;
        car.PricePerDay = request.PricePerDay;

        await _carService.UpdateAsync(car);
        return NoContent();
    }

    
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(string id)
    {
        await _carService.DeleteAsync(id);
        return NoContent();
    }
}
