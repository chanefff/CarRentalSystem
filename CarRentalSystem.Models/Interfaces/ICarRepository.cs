using CarRentalSystem.Models.Models;

namespace CarRentalSystem.Models.Interfaces;

public interface ICarRepository
{
    Task<Car?> GetByIdAsync(string id);
    Task<List<Car>> GetAllAsync();
    Task AddAsync(Car car);
    Task UpdateAsync(Car car);
    Task DeleteAsync(string id);
}
