using CarRentalSystem.Models.Interfaces;
using CarRentalSystem.Models.Models;

namespace CarRentalSystem.BL.Services;

public class CarService : ICarService
{
    private readonly ICarRepository _carRepository;

    public CarService(ICarRepository carRepository)
    {
        _carRepository = carRepository;
    }

    public async Task<List<Car>> GetAllAsync()
        => await _carRepository.GetAllAsync();

    public async Task<Car?> GetByIdAsync(string id)
        => await _carRepository.GetByIdAsync(id);

    public async Task AddAsync(Car car)
        => await _carRepository.AddAsync(car);

    public async Task UpdateAsync(Car car)
        => await _carRepository.UpdateAsync(car);

    public async Task DeleteAsync(string id)
        => await _carRepository.DeleteAsync(id);
}
