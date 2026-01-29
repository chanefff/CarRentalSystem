using CarRentalSystem.Models.Interfaces;
using CarRentalSystem.Models.Models;
using CarRentalSystem.DL.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace CarRentalSystem.DL.Repositories;

public class CarRepository : ICarRepository
{
    private readonly IMongoCollection<Car> _cars;

    public CarRepository(IOptionsMonitor<MongoSettings> options)
    {
        var client = new MongoClient(options.CurrentValue.ConnectionString);
        var database = client.GetDatabase(options.CurrentValue.DatabaseName);
        _cars = database.GetCollection<Car>("Cars");
    }

    public async Task<List<Car>> GetAllAsync()
        => await _cars.Find(_ => true).ToListAsync();

    public async Task<Car?> GetByIdAsync(string id)
        => await _cars.Find(c => c.Id == id).FirstOrDefaultAsync();

    public async Task AddAsync(Car car)
        => await _cars.InsertOneAsync(car);

    public async Task UpdateAsync(Car car)
        => await _cars.ReplaceOneAsync(c => c.Id == car.Id, car);

    public async Task DeleteAsync(string id)
        => await _cars.DeleteOneAsync(c => c.Id == id);
}
