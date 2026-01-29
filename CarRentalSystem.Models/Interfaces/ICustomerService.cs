using CarRentalSystem.Models.Models;

namespace CarRentalSystem.Models.Interfaces;

public interface ICustomerService
{
    Task AddAsync(Customer customer);
    Task<Customer?> GetByIdAsync(string id);
}
