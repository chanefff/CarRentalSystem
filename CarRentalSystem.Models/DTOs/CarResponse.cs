namespace CarRentalSystem.Models.DTOs;

public class CarResponse
{
    public string Id { get; set; } = null!;
    public string Brand { get; set; } = null!;
    public string Model { get; set; } = null!;
    public decimal PricePerDay { get; set; }
    public bool IsAvailable { get; set; }
}
