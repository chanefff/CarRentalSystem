namespace CarRentalSystem.Models.DTOs;

public class AddCarRequest
{
    public string Brand { get; set; } = null!;
    public string Model { get; set; } = null!;
    public decimal PricePerDay { get; set; }
}
