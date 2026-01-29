using CarRentalSystem.Models.Interfaces;
using CarRentalSystem.Models.Models;

namespace CarRentalSystem.BL.Services;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _customerRepository;

    public CustomerService(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public async Task AddAsync(Customer customer)
        => await _customerRepository.AddAsync(customer);

    public async Task<Customer?> GetByIdAsync(string id)
        => await _customerRepository.GetByIdAsync(id);
}
