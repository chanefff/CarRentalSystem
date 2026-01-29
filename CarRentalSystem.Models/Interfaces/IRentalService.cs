namespace CarRentalSystem.Models.Interfaces;

public interface IRentalService
{
    Task RentCarAsync(string carId, string customerId);
    Task ReturnCarAsync(string carId);
}
