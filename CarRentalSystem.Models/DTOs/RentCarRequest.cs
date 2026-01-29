namespace CarRentalSystem.Models.DTOs;

public class RentCarRequest
{
    public string CarId { get; set; } = null!;
    public string CustomerId { get; set; } = null!;
}
