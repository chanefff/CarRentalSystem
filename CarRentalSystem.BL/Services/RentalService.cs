using CarRentalSystem.Models.Interfaces;

namespace CarRentalSystem.BL.Services;

public class RentalService : IRentalService
{
    private readonly ICarRepository _carRepository;
    private readonly ICustomerRepository _customerRepository;

    public RentalService(
        ICarRepository carRepository,
        ICustomerRepository customerRepository)
    {
        _carRepository = carRepository;
        _customerRepository = customerRepository;
    }

    public async Task RentCarAsync(string carId, string customerId)
    {
        var car = await _carRepository.GetByIdAsync(carId)
            ?? throw new InvalidOperationException("Car not found");

        if (!car.IsAvailable)
            throw new InvalidOperationException("Car is not available");

        var customer = await _customerRepository.GetByIdAsync(customerId)
            ?? throw new InvalidOperationException("Customer not found");

        car.IsAvailable = false;
        await _carRepository.UpdateAsync(car);
    }

    public async Task ReturnCarAsync(string carId)
    {
        var car = await _carRepository.GetByIdAsync(carId)
            ?? throw new InvalidOperationException("Car not found");

        car.IsAvailable = true;
        await _carRepository.UpdateAsync(car);
    }
}
