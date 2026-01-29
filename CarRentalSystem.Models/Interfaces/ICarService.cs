using CarRentalSystem.Models.Models;

namespace CarRentalSystem.Models.Interfaces;

public interface ICarService
{
    Task<List<Car>> GetAllAsync();
    Task<Car?> GetByIdAsync(string id);
    Task AddAsync(Car car);
    Task UpdateAsync(Car car);
    Task DeleteAsync(string id);
}
