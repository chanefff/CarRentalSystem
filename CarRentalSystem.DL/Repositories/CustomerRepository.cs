using CarRentalSystem.Models.Interfaces;
using CarRentalSystem.Models.Models;
using CarRentalSystem.DL.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace CarRentalSystem.DL.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly IMongoCollection<Customer> _customers;

    public CustomerRepository(IOptionsMonitor<MongoSettings> options)
    {
        var client = new MongoClient(options.CurrentValue.ConnectionString);
        var database = client.GetDatabase(options.CurrentValue.DatabaseName);
        _customers = database.GetCollection<Customer>("Customers");
    }

    public async Task<Customer?> GetByIdAsync(string id)
        => await _customers.Find(c => c.Id == id).FirstOrDefaultAsync();

    public async Task AddAsync(Customer customer)
        => await _customers.InsertOneAsync(customer);
}
