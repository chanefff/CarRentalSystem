using CarRentalSystem.Models.Models;

namespace CarRentalSystem.Models.Interfaces;

public interface ICustomerRepository
{
    Task<Customer?> GetByIdAsync(string id);
    Task AddAsync(Customer customer);
}
